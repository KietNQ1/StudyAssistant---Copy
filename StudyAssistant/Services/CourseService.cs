using Microsoft.Extensions.Logging;
using BE.Models;
using BE.Services.Interfaces;
using BE.DTOs.Courses;
using BE.Repositories.Interfaces;
using System.Text.Json;

namespace BE.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly IWebScraperService _webScraperService;
        private readonly IVertexAIService _vertexAIService;
        private readonly ILogger<CourseService> _logger;

        public CourseService(
            ICourseRepository courseRepository,
            ITopicRepository topicRepository,
            IDocumentRepository documentRepository,
            IWebScraperService webScraperService,
            IVertexAIService vertexAIService,
            ILogger<CourseService> logger)
        {
            _courseRepository = courseRepository;
            _topicRepository = topicRepository;
            _documentRepository = documentRepository;
            _webScraperService = webScraperService;
            _vertexAIService = vertexAIService;
            _logger = logger;
        }

        // Core CRUD operations matching ICourseService interface
        public async Task<Course> CreateCourseAsync(CreateCourseDto dto, int userId)
        {
            var course = new Course
            {
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description,
                Subject = "General", // Default subject
                ThumbnailUrl = null,
                IsPublic = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            course = await _courseRepository.CreateAsync(course);
            _logger.LogInformation($"Created course {course.Id}: {course.Title}");
            return course;
        }

        public async Task<Course?> GetCourseByIdAsync(int courseId)
        {
            return await _courseRepository.GetByIdWithDetailsAsync(courseId);
        }

        public async Task<IEnumerable<CourseHistoryDto>> GetUserCourseHistoryAsync(int userId)
        {
            return await _courseRepository.GetUserCourseHistoryAsync(userId);
        }


        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _courseRepository.GetAllAsync();
        }

        public async Task<Course> UpdateCourseAsync(int courseId, UpdateCourseDto dto, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) throw new ArgumentException($"Course {courseId} not found or access denied");

            // Update only provided fields - matches Course model
            if (dto.Title != null) course.Title = dto.Title;
            if (dto.Description != null) course.Description = dto.Description;
            if (dto.Subject != null) course.Subject = dto.Subject;
            if (dto.ThumbnailUrl != null) course.ThumbnailUrl = dto.ThumbnailUrl;
            if (dto.IsPublic.HasValue) course.IsPublic = dto.IsPublic.Value;

            course = await _courseRepository.UpdateAsync(course);
            _logger.LogInformation($"Updated course {courseId}");
            return course;
        }

        public async Task<bool> DeleteCourseAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return false;

            var deleted = await _courseRepository.DeleteAsync(courseId);
            if (deleted)
            {
                _logger.LogInformation($"Deleted course {courseId}");
            }
            return deleted;
        }

        // Query operations
        public async Task<IEnumerable<Course>> GetUserCoursesAsync(int userId)
        {
            return await _courseRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<Course>> GetPublicCoursesAsync()
        {
            return await _courseRepository.GetPublicCoursesAsync();
        }

        public async Task<IEnumerable<Course>> SearchCoursesAsync(string searchTerm)
        {
            return await _courseRepository.SearchAsync(searchTerm);
        }

        public async Task<IEnumerable<Course>> SearchCoursesAsync(CourseSearchDto searchDto)
        {
            return await _courseRepository.SearchAsync(searchDto);
        }

        public async Task<IEnumerable<Course>> GetFeaturedCoursesAsync()
        {
            return await _courseRepository.GetFeaturedAsync(6);
        }

        public async Task<IEnumerable<Course>> GetRecentCoursesAsync(int count = 10)
        {
            return await _courseRepository.GetRecentAsync(count);
        }

        // Publishing operations
        public async Task<bool> PublishCourseAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return false;

            course.IsPublic = true;
            await _courseRepository.UpdateAsync(course);

            _logger.LogInformation($"Published course {courseId}");
            return true;
        }

        public async Task<bool> UnpublishCourseAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return false;

            course.IsPublic = false;
            await _courseRepository.UpdateAsync(course);

            _logger.LogInformation($"Unpublished course {courseId}");
            return true;
        }

        // Management operations
        public async Task<Course> CloneCourseAsync(int courseId, CloneCourseDto cloneDto, int userId)
        {
            var original = await _courseRepository.GetPublicByIdAsync(courseId);
            if (original == null) throw new ArgumentException($"Course {courseId} not found or not published");

            var clone = new Course
            {
                UserId = userId,
                Title = cloneDto.NewTitle,
                Description = cloneDto.NewDescription ?? original.Description,
                Subject = cloneDto.NewSubject ?? original.Subject,
                ThumbnailUrl = cloneDto.NewThumbnailUrl ?? original.ThumbnailUrl,
                IsPublic = cloneDto.MakePublic,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            clone = await _courseRepository.CreateAsync(clone);
            _logger.LogInformation($"Cloned course {courseId} to {clone.Id}: {clone.Title}");
            return clone;
        }

        public async Task<bool> ArchiveCourseAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return false;

            course.IsPublic = false;
            await _courseRepository.UpdateAsync(course);

            _logger.LogInformation($"Archived course {courseId}");
            return true;
        }

        // Permission checks
        public async Task<bool> CanUserAccessCourseAsync(int userId, int courseId)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null) return false;

            // User can access if they own it or if it's published
            return course.UserId == userId || course.IsPublic;
        }

        public async Task<bool> CanUserEditCourseAsync(int userId, int courseId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            return course != null;
        }

        public async Task<bool> IsCoursePlacementAsync(int courseId)
        {
            return await _courseRepository.IsPublicAsync(courseId);
        }

        // AI course generation
        public async Task<Course> GenerateCourseFromDocumentsAsync(GenerateCourseFromDocumentsDto dto, int userId)
        {
            var hasDocuments = dto.DocumentIds != null && dto.DocumentIds.Any();
            var hasUrls = dto.Urls != null && dto.Urls.Any();

            if (!hasDocuments && !hasUrls)
            {
                throw new ArgumentException("Please provide at least one document or URL.");
            }

            var contentParts = new List<string>();
            var documents = new List<Document>();

            if (hasDocuments)
            {
                documents = await _documentRepository.GetDocumentsWithCourseByIdsAsync(dto.DocumentIds!);

                if (documents.Count != dto.DocumentIds!.Count)
                {
                    throw new ArgumentException("Some documents were not found");
                }

                if (documents.Any(d => d.Course?.UserId != userId))
                {
                    throw new UnauthorizedAccessException("You do not have permission to use one or more documents.");
                }

                foreach (var doc in documents)
                {
                    if (!string.IsNullOrWhiteSpace(doc.ExtractedText))
                    {
                        contentParts.Add($"=== Document: {doc.Title} ===\n{doc.ExtractedText}");
                    }
                }
            }

            if (hasUrls)
            {
                if (dto.Urls!.Count > 10)
                {
                    throw new ArgumentException("Maximum 10 URLs allowed per request");
                }

                var webContents = await _webScraperService.ExtractContentFromUrlsAsync(dto.Urls);
                foreach (var webContent in webContents)
                {
                    if (webContent.Success && !string.IsNullOrWhiteSpace(webContent.Content))
                    {
                        contentParts.Add($"=== Web Page: {webContent.Title} ===\nURL: {webContent.Url}\n{webContent.Content}");
                    }
                    else
                    {
                        contentParts.Add($"=== Failed to fetch: {webContent.Url} ===\nError: {webContent.Error}");
                    }
                }
            }

            if (!contentParts.Any())
            {
                throw new ArgumentException("No content available. Please provide documents with extracted text or valid URLs.");
            }

            var aggregatedContent = string.Join("\n\n--- Content Separator ---\n\n", contentParts);
            if (aggregatedContent.Length > 50000)
            {
                aggregatedContent = aggregatedContent[..50000] + "\n[Content truncated due to length...]";
            }

            string aiResponse;
            try
            {
                aiResponse = await _vertexAIService.GenerateCourseStructureAsync(
                    aggregatedContent,
                    dto.UserGoal ?? string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI generation failed");
                throw new InvalidOperationException($"AI generation failed: {ex.Message}");
            }

            CourseStructureResponse? courseStructure;
            try
            {
                var cleanResponse = CleanAiResponse(aiResponse);
                courseStructure = JsonSerializer.Deserialize<CourseStructureResponse>(
                    cleanResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (courseStructure == null)
                {
                    throw new JsonException("AI response was empty.");
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse AI response: {Response}", aiResponse);
                throw new ArgumentException($"Failed to parse AI response: {ex.Message}. Response: {aiResponse}");
            }

            if (courseStructure.Topics == null || !courseStructure.Topics.Any())
            {
                throw new ArgumentException("AI response did not include any topics.");
            }

            var course = new Course
            {
                UserId = userId,
                Title = dto.CourseName ?? courseStructure.CourseTitle,
                Description = courseStructure.CourseDescription,
                Subject = "AI Generated",
                IsPublic = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            course = await _courseRepository.CreateAsync(course);

            if (documents.Any())
            {
                foreach (var doc in documents)
                {
                    doc.CourseId = course.Id;
                    doc.Course = course;
                }

                await _documentRepository.SaveChangesAsync();
            }

            var topics = courseStructure.Topics;
            var orderIndex = 0;
            foreach (var topicDto in topics)
            {
                var topic = new Topic
                {
                    CourseId = course.Id,
                    Course = course,
                    Title = topicDto.Title,
                    Description = topicDto.Description,
                    Content = topicDto.Content,
                    OrderIndex = orderIndex++,
                    EstimatedTimeMinutes = topicDto.EstimatedTimeMinutes,
                    IsCompleted = false
                };

                var createdTopic = await _topicRepository.CreateAsync(topic);

                if (topicDto.Subtopics == null || !topicDto.Subtopics.Any())
                {
                    continue;
                }

                var subOrderIndex = 0;
                foreach (var subtopicDto in topicDto.Subtopics)
                {
                    var subtopic = new Topic
                    {
                        CourseId = course.Id,
                        Course = course,
                        ParentTopicId = createdTopic.Id,
                        Title = subtopicDto.Title,
                        Description = subtopicDto.Description,
                        Content = subtopicDto.Content,
                        OrderIndex = subOrderIndex++,
                        EstimatedTimeMinutes = subtopicDto.EstimatedTimeMinutes,
                        IsCompleted = false
                    };

                    await _topicRepository.CreateAsync(subtopic);
                }
            }

            var createdCourse = await _courseRepository.GetByIdWithDetailsAsync(course.Id);
            return createdCourse ?? course;
        }

        // Statistics operations
        public async Task<CourseStatsDto> GetCourseStatsAsync(int courseId)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null) throw new ArgumentException($"Course {courseId} not found");

            // Basic stats - can be enhanced when enrollment/progress systems are ready
            return new CourseStatsDto
            {
                CourseId = courseId,
                TotalEnrollments = 0, // TODO: Count from enrollment table
                ActiveLearners = 0,   // TODO: Count active learners
                CompletionCount = 0,  // TODO: Count completions
                CompletionRate = 0,   // TODO: Calculate completion rate
                AverageRating = 0,    // TODO: Calculate from ratings
                TotalTopics = await _courseRepository.CountTopicsAsync(courseId),
                TotalDocuments = await _courseRepository.CountDocumentsAsync(courseId),
                TotalQuizzes = await _courseRepository.CountQuizzesAsync(courseId),
                LastActivity = course.UpdatedAt
            };
        }

        public Task<int> GetTotalEnrollmentsAsync(int courseId)
        {
            // TODO: Implement when enrollment system is ready
            return Task.FromResult(0);
        }

        public Task<double> GetAverageRatingAsync(int courseId)
        {
            // TODO: Implement when rating system is ready  
            return Task.FromResult(0.0);
        }

        private static string CleanAiResponse(string aiResponse)
        {
            if (string.IsNullOrWhiteSpace(aiResponse))
            {
                return string.Empty;
            }

            var cleanResponse = aiResponse.Trim();
            if (cleanResponse.StartsWith("```json"))
            {
                cleanResponse = cleanResponse[7..];
            }

            if (cleanResponse.StartsWith("```"))
            {
                cleanResponse = cleanResponse[3..];
            }

            if (cleanResponse.EndsWith("```"))
            {
                cleanResponse = cleanResponse[..^3];
            }

            return cleanResponse.Trim();
        }
    }
}
