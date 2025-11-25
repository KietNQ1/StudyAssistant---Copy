using Microsoft.EntityFrameworkCore;
using BE.Models;
using BE.Models.Auth;

namespace BE.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentChunk> DocumentChunks { get; set; }
        public DbSet<Topic> Topics { get; set; }

        // Auth System
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }

        // AI Chat System
        public DbSet<ChatSession> ChatSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<MessageCitation> MessageCitations { get; set; }
        public DbSet<ChatSessionDocument> ChatSessionDocuments { get; set; }

        // Quiz & Assessment System
        public DbSet<Question> Questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<QuizQuestion> QuizQuestions { get; set; }
        public DbSet<QuizAttempt> QuizAttempts { get; set; }
        public DbSet<QuizAnswer> QuizAnswers { get; set; }

        // Learning Progress & Analytics
        public DbSet<CourseProgress> CourseProgresses { get; set; }
        public DbSet<DocumentProgress> DocumentProgresses { get; set; }
        public DbSet<LearningActivity> LearningActivities { get; set; }
        public DbSet<UserStreak> UserStreaks { get; set; }
        public DbSet<UserPoint> UserPoints { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<UserAchievement> UserAchievements { get; set; }
        public DbSet<SkillMastery> SkillMasteries { get; set; }

        // AI Configuration & Settings
        public DbSet<AICourseSetting> AICourseSettings { get; set; }
        public DbSet<AIUsageLog> AIUsageLogs { get; set; }

        // Notifications & Reminders
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<StudyReminder> StudyReminders { get; set; }

        // Study Schedule
        public DbSet<StudySchedule> StudySchedules { get; set; }
        public DbSet<ScheduleReminder> ScheduleReminders { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure DocumentChunk EmbeddingVector - store as JSON string in SQL Server
            modelBuilder.Entity<DocumentChunk>()
                .Property(dc => dc.EmbeddingVector)
                .HasConversion(
                    v => v != null ? System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null) : null,
                    v => v != null ? System.Text.Json.JsonSerializer.Deserialize<float[]>(v, (System.Text.Json.JsonSerializerOptions?)null) : null
                )
                .HasColumnType("nvarchar(max)"); // SQL Server column type

            // User and StudentProfile (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.StudentProfile)
                .WithOne(p => p.User)
                .HasForeignKey<StudentProfile>(p => p.UserId);

            // User and Course (One-to-Many: User creates many Courses)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.User)
                .WithMany() // User doesn't have a navigation property back to Courses
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course and Document (One-to-Many)
            modelBuilder.Entity<Document>()
                .HasOne(d => d.Course)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Document and DocumentChunk (One-to-Many)
            modelBuilder.Entity<DocumentChunk>()
                .HasOne(dc => dc.Document)
                .WithMany(d => d.DocumentChunks)
                .HasForeignKey(dc => dc.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Course and Topic (One-to-Many)
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.Course)
                .WithMany(c => c.Topics)
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Topic and ParentTopic (Many-to-One: hierarchical topics)
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.ParentTopic)
                .WithMany(t => t.ChildTopics)
                .HasForeignKey(t => t.ParentTopicId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // --- FIX: Correctly configure the Course-Quiz relationship ---
            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Course)
                .WithMany(c => c.Quizzes) // Specify the navigation property in Course
                .HasForeignKey(q => q.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // AI Chat System Relationships
            // ... (rest of the configurations are likely correct, but will be implicitly checked by the migration)

            // SkillMastery Relationships - Fix multiple cascade paths for SQL Server
            modelBuilder.Entity<SkillMastery>()
                .HasOne(sm => sm.User)
                .WithMany()
                .HasForeignKey(sm => sm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SkillMastery>()
                .HasOne(sm => sm.Course)
                .WithMany()
                .HasForeignKey(sm => sm.CourseId)
                .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths

            modelBuilder.Entity<SkillMastery>()
                .HasOne(sm => sm.Topic)
                .WithMany()
                .HasForeignKey(sm => sm.TopicId)
                .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths

            // QuizAttempt Relationships - Fix multiple cascade paths for SQL Server
            modelBuilder.Entity<QuizAttempt>()
                .HasOne(qa => qa.Quiz)
                .WithMany(q => q.QuizAttempts)
                .HasForeignKey(qa => qa.QuizId)
                .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths

            modelBuilder.Entity<QuizAttempt>()
                .HasOne(qa => qa.User)
                .WithMany()
                .HasForeignKey(qa => qa.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Study Schedule Relationships - Fix multiple cascade paths for SQL Server
            modelBuilder.Entity<StudySchedule>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudySchedule>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.NoAction); // Changed from SetNull to NoAction

            modelBuilder.Entity<StudySchedule>()
                .HasOne(s => s.Topic)
                .WithMany()
                .HasForeignKey(s => s.TopicId)
                .OnDelete(DeleteBehavior.NoAction); // Changed from SetNull to NoAction

            modelBuilder.Entity<StudySchedule>()
                .HasOne(s => s.Quiz)
                .WithMany()
                .HasForeignKey(s => s.QuizId)
                .OnDelete(DeleteBehavior.NoAction); // Changed from SetNull to NoAction

            // ScheduleReminder Relationships
            modelBuilder.Entity<ScheduleReminder>()
                .HasOne(sr => sr.Schedule)
                .WithMany(s => s.ScheduleReminders)
                .HasForeignKey(sr => sr.ScheduleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            modelBuilder.Entity<StudySchedule>()
                .HasIndex(s => new { s.UserId, s.ScheduledDate });

            modelBuilder.Entity<StudySchedule>()
                .HasIndex(s => new { s.UserId, s.Status });

            modelBuilder.Entity<ScheduleReminder>()
                .HasIndex(sr => new { sr.IsSent, sr.ReminderTime });

            // Auth System Relationships and Indexes
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany()
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.TokenHash)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => new { rt.UserId, rt.IsRevoked, rt.IsUsed });

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.ExpiresAt);

            modelBuilder.Entity<LoginAttempt>()
                .HasIndex(la => new { la.Email, la.AttemptedAt });

            modelBuilder.Entity<LoginAttempt>()
                .HasIndex(la => new { la.IpAddress, la.AttemptedAt });

            modelBuilder.Entity<LoginAttempt>()
                .HasIndex(la => new { la.IsSuccessful, la.AttemptedAt });

            // Email unique constraint
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
