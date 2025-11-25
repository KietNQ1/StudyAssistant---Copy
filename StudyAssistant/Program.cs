using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using BE.Data;
using BE.Helpers;
using BE.Repositories;
using BE.Repositories.Interfaces;
using BE.Services;
using BE.Services.Interfaces;
using System.Text.Json.Serialization;
// nơi chứa AutoMapperProfile



var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env file
DotNetEnv.Env.Load();

// Add services to the container.


// Configure DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Settings
var privateKey = Environment.GetEnvironmentVariable("JWT_PRIVATE_KEY") ?? 
                 throw new InvalidOperationException("JWT_PRIVATE_KEY not found in environment variables");
var publicKey = Environment.GetEnvironmentVariable("JWT_PUBLIC_KEY") ?? 
                throw new InvalidOperationException("JWT_PUBLIC_KEY not found in environment variables");

// Replace literal \n with actual newlines (needed for .env file format)
privateKey = privateKey.Replace("\\n", "\n");
publicKey = publicKey.Replace("\\n", "\n");

var jwtSettings = new JwtSettings
{
    PrivateKey = privateKey,
    PublicKey = publicKey,
    Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "StudyAssistantAPI",
    Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "StudyAssistantClient",
    AccessTokenExpirationMinutes = int.Parse(Environment.GetEnvironmentVariable("JWT_ACCESS_TOKEN_EXPIRATION_MINUTES") ?? "15"),
    RefreshTokenExpirationDays = int.Parse(Environment.GetEnvironmentVariable("JWT_REFRESH_TOKEN_EXPIRATION_DAYS") ?? "7")
};

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddScoped<JwtTokenGenerator>();

// Configure Authentication with JWT
using var rsa = RSA.Create();
rsa.ImportFromPem(publicKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new RsaSecurityKey(rsa),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// Register Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ITopicRepository, TopicRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();

// Register Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// TODO: Add more interface registrations as they are implemented:
// builder.Services.AddScoped<IDocumentService, DocumentService>();
// builder.Services.AddScoped<IQuizService, QuizService>();
// builder.Services.AddScoped<IQuestionService, QuestionService>();
// builder.Services.AddScoped<IQuizAttemptService, QuizAttemptService>();
// builder.Services.AddScoped<IChatSessionService, ChatSessionService>();
// builder.Services.AddScoped<IChatMessageService, ChatMessageService>();
// builder.Services.AddScoped<IAIService, AIService>();
// builder.Services.AddScoped<IProgressService, ProgressService>();
// builder.Services.AddScoped<IAchievementService, AchievementService>();
// builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
// builder.Services.AddScoped<IUserService, UserService>();
// builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
// builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());



builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Register HttpClient for services that need it
builder.Services.AddHttpClient();

// Register custom services
builder.Services.AddScoped<IVertexAIService, VertexAIService>();
builder.Services.AddScoped<IWebScraperService, WebScraperService>();



// Configure CORS with specific origins from configuration
var allowedOrigins = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS")?.Split(',') 
                      ?? new[] { "http://localhost:5173", "http://localhost:3000", "http://localhost:5174" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Allow credentials for better security
    });
});
var app = builder.Build();

// Seed database on startup (only in Development)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await DbSeeder.SeedAsync(context);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseCors("AllowSpecificOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
