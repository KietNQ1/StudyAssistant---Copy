using Microsoft.EntityFrameworkCore;
using BE.Models;
using System.Security.Cryptography;
using System.Text;

namespace BE.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (await context.Users.AnyAsync())
            {
                Console.WriteLine("Database already seeded. Skipping...");
                return;
            }

            Console.WriteLine("Starting database seeding...");

            // Seed Users
            var users = await SeedUsersAsync(context);
            
            // Seed Student Profiles
            await SeedStudentProfilesAsync(context, users);
            
            // Seed Courses
            var courses = await SeedCoursesAsync(context, users);
            
            // Seed Topics
            var topics = await SeedTopicsAsync(context, courses);
            
            // Seed Documents
            await SeedDocumentsAsync(context, courses);
            
            // Seed Questions
            var questions = await SeedQuestionsAsync(context, courses, topics);
            
            // Seed Quizzes
            var quizzes = await SeedQuizzesAsync(context, courses, topics, users);
            
            // Seed Quiz Questions
            await SeedQuizQuestionsAsync(context, quizzes, questions);
            
            // Seed Achievements
            await SeedAchievementsAsync(context);

            await context.SaveChangesAsync();
            Console.WriteLine("Database seeding completed successfully!");
        }

        private static async Task<List<User>> SeedUsersAsync(ApplicationDbContext context)
        {
            var users = new List<User>
            {
                new User
                {
                    Email = "admin@studyassistant.com",
                    PasswordHash = HashPassword("Admin@123"),
                    FullName = "Admin User",
                    Role = "admin",
                    SubscriptionTier = "enterprise",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new User
                {
                    Email = "teacher1@studyassistant.com",
                    PasswordHash = HashPassword("Teacher@123"),
                    FullName = "John Smith",
                    Role = "teacher",
                    SubscriptionTier = "premium",
                    CreatedAt = DateTime.UtcNow.AddDays(-25),
                    UpdatedAt = DateTime.UtcNow.AddDays(-25)
                },
                new User
                {
                    Email = "teacher2@studyassistant.com",
                    PasswordHash = HashPassword("Teacher@123"),
                    FullName = "Sarah Johnson",
                    Role = "teacher",
                    SubscriptionTier = "premium",
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new User
                {
                    Email = "student1@studyassistant.com",
                    PasswordHash = HashPassword("Student@123"),
                    FullName = "Michael Brown",
                    Role = "student",
                    SubscriptionTier = "free",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                    LastLoginAt = DateTime.UtcNow.AddHours(-2)
                },
                new User
                {
                    Email = "student2@studyassistant.com",
                    PasswordHash = HashPassword("Student@123"),
                    FullName = "Emily Davis",
                    Role = "student",
                    SubscriptionTier = "premium",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                    LastLoginAt = DateTime.UtcNow.AddHours(-5)
                },
                new User
                {
                    Email = "student3@studyassistant.com",
                    PasswordHash = HashPassword("Student@123"),
                    FullName = "David Wilson",
                    Role = "student",
                    SubscriptionTier = "free",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
            Console.WriteLine($"Seeded {users.Count} users");

            return users;
        }

        private static async Task SeedStudentProfilesAsync(ApplicationDbContext context, List<User> users)
        {
            var studentUsers = users.Where(u => u.Role == "student").ToList();
            var profiles = new List<StudentProfile>();

            if (studentUsers.Count > 0)
            {
                profiles.Add(new StudentProfile
                {
                    UserId = studentUsers[0].Id,
                    GradeLevel = "undergrad",
                    Major = "Computer Science",
                    LearningStyle = "visual",
                    Goals = "Learn programming and develop AI skills",
                    Preferences = "{\"preferredLanguage\":\"en\",\"notificationEnabled\":true}"
                });
            }

            if (studentUsers.Count > 1)
            {
                profiles.Add(new StudentProfile
                {
                    UserId = studentUsers[1].Id,
                    GradeLevel = "high_school",
                    Major = "Mathematics",
                    LearningStyle = "auditory",
                    Goals = "Improve mathematics knowledge and prepare for college entrance exams",
                    Preferences = "{\"preferredLanguage\":\"en\",\"notificationEnabled\":true}"
                });
            }

            if (studentUsers.Count > 2)
            {
                profiles.Add(new StudentProfile
                {
                    UserId = studentUsers[2].Id,
                    GradeLevel = "grad",
                    Major = "Engineering",
                    LearningStyle = "kinesthetic",
                    Goals = "Research and develop engineering projects",
                    Preferences = "{\"preferredLanguage\":\"en\",\"notificationEnabled\":false}"
                });
            }

            if (profiles.Any())
            {
                await context.StudentProfiles.AddRangeAsync(profiles);
                await context.SaveChangesAsync();
                Console.WriteLine($"Seeded {profiles.Count} student profiles");
            }
        }

        private static async Task<List<Course>> SeedCoursesAsync(ApplicationDbContext context, List<User> users)
        {
            var teacherUsers = users.Where(u => u.Role == "teacher").ToList();
            if (!teacherUsers.Any()) return new List<Course>();

            var courses = new List<Course>
            {
                new Course
                {
                    UserId = teacherUsers[0].Id,
                    Title = "C# Programming Basics",
                    Description = "An introductory course on the C# programming language from basics to advanced. Students will master OOP concepts, LINQ, and Entity Framework.",
                    Subject = "Programming",
                    ThumbnailUrl = "https://example.com/thumbnails/csharp-basic.jpg",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new Course
                {
                    UserId = teacherUsers[0].Id,
                    Title = "Entity Framework Core Advanced",
                    Description = "An in-depth course on Entity Framework Core, including migrations, relationships, and performance optimization.",
                    Subject = "Database",
                    ThumbnailUrl = "https://example.com/thumbnails/ef-core.jpg",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-18),
                    UpdatedAt = DateTime.UtcNow.AddDays(-18)
                },
                new Course
                {
                    UserId = teacherUsers.Count > 1 ? teacherUsers[1].Id : teacherUsers[0].Id,
                    Title = "General Mathematics",
                    Description = "A basic mathematics course covering algebra, calculus, and geometry. Suitable for high school students and first-year college students.",
                    Subject = "Mathematics",
                    ThumbnailUrl = "https://example.com/thumbnails/math-basic.jpg",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new Course
                {
                    UserId = teacherUsers[0].Id,
                    Title = "ASP.NET Core Web API",
                    Description = "Build RESTful APIs with ASP.NET Core, including authentication, authorization, and best practices.",
                    Subject = "Web Development",
                    ThumbnailUrl = "https://example.com/thumbnails/aspnet-api.jpg",
                    IsPublic = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10)
                }
            };

            await context.Courses.AddRangeAsync(courses);
            await context.SaveChangesAsync();
            Console.WriteLine($"Seeded {courses.Count} courses");

            return courses;
        }

        private static async Task<List<Topic>> SeedTopicsAsync(ApplicationDbContext context, List<Course> courses)
        {
            if (!courses.Any()) return new List<Topic>();

            var topics = new List<Topic>();
            var csharpCourse = courses.FirstOrDefault(c => c.Title.Contains("C#"));
            var efCourse = courses.FirstOrDefault(c => c.Title.Contains("Entity Framework"));
            var mathCourse = courses.FirstOrDefault(c => c.Title.Contains("Mathematics"));

            // Topics for C# course
            if (csharpCourse != null)
            {
                var topic1 = new Topic
                {
                    CourseId = csharpCourse.Id,
                    Course = csharpCourse,
                    Title = "Introduction to C#",
                    Description = "Overview of the C# language and .NET Framework",
                    Content = "<h2>Introduction to C#</h2><p>C# is an object-oriented programming language developed by Microsoft...</p>",
                    OrderIndex = 1,
                    EstimatedTimeMinutes = 30,
                    IsCompleted = false
                };
                topics.Add(topic1);

                var topic2 = new Topic
                {
                    CourseId = csharpCourse.Id,
                    Course = csharpCourse,
                    Title = "Variables and Data Types",
                    Description = "Learn about basic data types in C#",
                    Content = "<h2>Variables and Data Types</h2><p>C# supports many data types such as int, string, bool...</p>",
                    OrderIndex = 2,
                    EstimatedTimeMinutes = 45,
                    IsCompleted = false
                };
                topics.Add(topic2);

                var topic3 = new Topic
                {
                    CourseId = csharpCourse.Id,
                    Course = csharpCourse,
                    Title = "Object-Oriented Programming",
                    Description = "Classes, Objects, Inheritance, and Polymorphism",
                    Content = "<h2>OOP in C#</h2><p>Object-oriented programming is one of the powerful features of C#...</p>",
                    OrderIndex = 3,
                    EstimatedTimeMinutes = 60,
                    IsCompleted = false
                };
                topics.Add(topic3);
            }

            // Topics for EF Core course
            if (efCourse != null)
            {
                topics.Add(new Topic
                {
                    CourseId = efCourse.Id,
                    Course = efCourse,
                    Title = "Installing and Configuring Entity Framework Core",
                    Description = "Guide to installing EF Core and configuring DbContext",
                    Content = "<h2>Installing EF Core</h2><p>Entity Framework Core is an ORM framework for .NET...</p>",
                    OrderIndex = 1,
                    EstimatedTimeMinutes = 30,
                    IsCompleted = false
                });

                topics.Add(new Topic
                {
                    CourseId = efCourse.Id,
                    Course = efCourse,
                    Title = "Migrations and Database Schema",
                    Description = "Creating and managing migrations in EF Core",
                    Content = "<h2>Migrations</h2><p>Migrations help manage database schema changes...</p>",
                    OrderIndex = 2,
                    EstimatedTimeMinutes = 45,
                    IsCompleted = false
                });
            }

            // Topics for Math course
            if (mathCourse != null)
            {
                topics.Add(new Topic
                {
                    CourseId = mathCourse.Id,
                    Course = mathCourse,
                    Title = "Linear Algebra",
                    Description = "Matrices, determinants, and systems of linear equations",
                    Content = "<h2>Linear Algebra</h2><p>Linear algebra is the foundation of many areas of mathematics...</p>",
                    OrderIndex = 1,
                    EstimatedTimeMinutes = 90,
                    IsCompleted = false
                });

                topics.Add(new Topic
                {
                    CourseId = mathCourse.Id,
                    Course = mathCourse,
                    Title = "Calculus",
                    Description = "Derivatives, integrals, and limits",
                    Content = "<h2>Calculus</h2><p>Calculus is an important branch of mathematics...</p>",
                    OrderIndex = 2,
                    EstimatedTimeMinutes = 120,
                    IsCompleted = false
                });
            }

            await context.Topics.AddRangeAsync(topics);
            await context.SaveChangesAsync();

            // Set ParentTopicId for hierarchical topics after they have IDs
            if (csharpCourse != null)
            {
                var savedTopics = await context.Topics
                    .Where(t => t.CourseId == csharpCourse.Id)
                    .OrderBy(t => t.OrderIndex)
                    .ToListAsync();
                
                if (savedTopics.Count >= 3)
                {
                    savedTopics[2].ParentTopicId = savedTopics[0].Id; // topic3 references topic1
                    await context.SaveChangesAsync();
                }
            }

            Console.WriteLine($"Seeded {topics.Count} topics");

            return topics;
        }

        private static async Task SeedDocumentsAsync(ApplicationDbContext context, List<Course> courses)
        {
            if (!courses.Any()) return;

            var documents = new List<Document>();
            var csharpCourse = courses.FirstOrDefault(c => c.Title.Contains("C#"));
            var efCourse = courses.FirstOrDefault(c => c.Title.Contains("Entity Framework"));

            if (csharpCourse != null)
            {
                documents.Add(new Document
                {
                    CourseId = csharpCourse.Id,
                    Title = "C# Programming Guide.pdf",
                    FileType = "pdf",
                    FileUrl = "https://example.com/documents/csharp-guide.pdf",
                    FileSize = 2048000,
                    ProcessingStatus = "completed",
                    ExtractedText = "C# Programming Guide - Complete reference for C# programming language...",
                    PageCount = 150,
                    UploadedAt = DateTime.UtcNow.AddDays(-18),
                    ProcessedAt = DateTime.UtcNow.AddDays(-18)
                });
            }

            if (efCourse != null)
            {
                documents.Add(new Document
                {
                    CourseId = efCourse.Id,
                    Title = "EF Core Documentation.pdf",
                    FileType = "pdf",
                    FileUrl = "https://example.com/documents/ef-core-docs.pdf",
                    FileSize = 1536000,
                    ProcessingStatus = "completed",
                    ExtractedText = "Entity Framework Core Documentation - Learn how to use EF Core...",
                    PageCount = 200,
                    UploadedAt = DateTime.UtcNow.AddDays(-15),
                    ProcessedAt = DateTime.UtcNow.AddDays(-15)
                });
            }

            if (documents.Any())
            {
                await context.Documents.AddRangeAsync(documents);
                await context.SaveChangesAsync();
                Console.WriteLine($"Seeded {documents.Count} documents");
            }
        }

        private static async Task<List<Question>> SeedQuestionsAsync(ApplicationDbContext context, List<Course> courses, List<Topic> topics)
        {
            if (!courses.Any()) return new List<Question>();

            var questions = new List<Question>();
            var csharpCourse = courses.FirstOrDefault(c => c.Title.Contains("C#"));
            var csharpTopic = topics.FirstOrDefault(t => t.CourseId == csharpCourse?.Id && t.Title.Contains("Introduction"));

            if (csharpCourse != null)
            {
                // Question 1
                var question1 = new Question
                {
                    CourseId = csharpCourse.Id,
                    TopicId = csharpTopic?.Id,
                    QuestionType = "multiple_choice",
                    QuestionText = "Which company developed C#?",
                    DifficultyLevel = "easy",
                    Points = 10,
                    Explanation = "C# was developed by Microsoft in 2000.",
                    GeneratedByAi = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                };
                questions.Add(question1);

                // Question 2
                var question2 = new Question
                {
                    CourseId = csharpCourse.Id,
                    TopicId = csharpTopic?.Id,
                    QuestionType = "multiple_choice",
                    QuestionText = "Which of the following data types is NOT a value type in C#?",
                    DifficultyLevel = "medium",
                    Points = 15,
                    Explanation = "String is a reference type, not a value type.",
                    GeneratedByAi = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                };
                questions.Add(question2);

                // Question 3
                var question3 = new Question
                {
                    CourseId = csharpCourse.Id,
                    QuestionType = "true_false",
                    QuestionText = "C# supports multiple inheritance.",
                    DifficultyLevel = "medium",
                    Points = 10,
                    Explanation = "C# does not support multiple inheritance for classes, but it supports multiple interface implementation.",
                    GeneratedByAi = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-9)
                };
                questions.Add(question3);
            }

            await context.Questions.AddRangeAsync(questions);
            await context.SaveChangesAsync();

            // Seed Question Options
            var questionOptions = new List<QuestionOption>();
            if (questions.Count >= 1)
            {
                // Options for Question 1
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[0].Id,
                    OptionText = "Microsoft",
                    IsCorrect = true,
                    OrderIndex = 1
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[0].Id,
                    OptionText = "Google",
                    IsCorrect = false,
                    OrderIndex = 2
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[0].Id,
                    OptionText = "Apple",
                    IsCorrect = false,
                    OrderIndex = 3
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[0].Id,
                    OptionText = "Oracle",
                    IsCorrect = false,
                    OrderIndex = 4
                });
            }

            if (questions.Count >= 2)
            {
                // Options for Question 2
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[1].Id,
                    OptionText = "int",
                    IsCorrect = false,
                    OrderIndex = 1
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[1].Id,
                    OptionText = "string",
                    IsCorrect = true,
                    OrderIndex = 2
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[1].Id,
                    OptionText = "bool",
                    IsCorrect = false,
                    OrderIndex = 3
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[1].Id,
                    OptionText = "double",
                    IsCorrect = false,
                    OrderIndex = 4
                });
            }

            if (questions.Count >= 3)
            {
                // Options for Question 3 (True/False)
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[2].Id,
                    OptionText = "True",
                    IsCorrect = false,
                    OrderIndex = 1
                });
                questionOptions.Add(new QuestionOption
                {
                    QuestionId = questions[2].Id,
                    OptionText = "False",
                    IsCorrect = true,
                    OrderIndex = 2
                });
            }

            if (questionOptions.Any())
            {
                await context.QuestionOptions.AddRangeAsync(questionOptions);
                await context.SaveChangesAsync();
                Console.WriteLine($"Seeded {questions.Count} questions with {questionOptions.Count} options");
            }

            return questions;
        }

        private static async Task<List<Quiz>> SeedQuizzesAsync(ApplicationDbContext context, List<Course> courses, List<Topic> topics, List<User> users)
        {
            if (!courses.Any() || !users.Any()) return new List<Quiz>();

            var quizzes = new List<Quiz>();
            var csharpCourse = courses.FirstOrDefault(c => c.Title.Contains("C#"));
            var teacher = users.FirstOrDefault(u => u.Role == "teacher");

            if (csharpCourse != null && teacher != null)
            {
                quizzes.Add(new Quiz
                {
                    CourseId = csharpCourse.Id,
                    TopicId = topics.FirstOrDefault(t => t.CourseId == csharpCourse.Id)?.Id,
                    CreatedBy = teacher.Id,
                    Title = "C# Basics Quiz",
                    Description = "Test your basic knowledge of C#",
                    TimeLimitMinutes = 30,
                    PassingScore = 60,
                    ShuffleQuestions = true,
                    ShuffleOptions = true,
                    IsPublished = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                });
            }

            if (quizzes.Any())
            {
                await context.Quizzes.AddRangeAsync(quizzes);
                await context.SaveChangesAsync();
                Console.WriteLine($"Seeded {quizzes.Count} quizzes");
            }

            return quizzes;
        }

        private static async Task SeedQuizQuestionsAsync(ApplicationDbContext context, List<Quiz> quizzes, List<Question> questions)
        {
            if (!quizzes.Any() || !questions.Any()) return;

            var quizQuestions = new List<QuizQuestion>();
            var quiz = quizzes[0];

            // Add first 2 questions to the quiz
            for (int i = 0; i < Math.Min(2, questions.Count); i++)
            {
                quizQuestions.Add(new QuizQuestion
                {
                    QuizId = quiz.Id,
                    QuestionId = questions[i].Id,
                    OrderIndex = i + 1,
                    PointsOverride = questions[i].Points
                });
            }

            if (quizQuestions.Any())
            {
                await context.QuizQuestions.AddRangeAsync(quizQuestions);
                await context.SaveChangesAsync();
                Console.WriteLine($"Seeded {quizQuestions.Count} quiz questions");
            }
        }

        private static async Task SeedAchievementsAsync(ApplicationDbContext context)
        {
            var achievements = new List<Achievement>
            {
                new Achievement
                {
                    Name = "Beginner",
                    Description = "Complete your first lesson",
                    BadgeIconUrl = "https://example.com/badges/beginner.png",
                    Criteria = "{\"completedLessons\":1}",
                    PointsReward = 10
                },
                new Achievement
                {
                    Name = "Dedicated Learner",
                    Description = "Study for 7 consecutive days",
                    BadgeIconUrl = "https://example.com/badges/streak-7.png",
                    Criteria = "{\"streakDays\":7}",
                    PointsReward = 50
                },
                new Achievement
                {
                    Name = "First Pass",
                    Description = "Pass your first quiz",
                    BadgeIconUrl = "https://example.com/badges/first-quiz.png",
                    Criteria = "{\"passedQuizzes\":1}",
                    PointsReward = 25
                },
                new Achievement
                {
                    Name = "Expert",
                    Description = "Complete 10 courses",
                    BadgeIconUrl = "https://example.com/badges/expert.png",
                    Criteria = "{\"completedCourses\":10}",
                    PointsReward = 200
                }
            };

            await context.Achievements.AddRangeAsync(achievements);
            await context.SaveChangesAsync();
            Console.WriteLine($"Seeded {achievements.Count} achievements");
        }

        // Simple password hashing using SHA256 (for seeding purposes)
        // In production, use BCrypt or ASP.NET Core Identity's PasswordHasher
        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}

