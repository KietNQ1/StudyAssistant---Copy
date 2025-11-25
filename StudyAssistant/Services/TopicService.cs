using Microsoft.Extensions.Logging;
using BE.Models;
using BE.DTOs.Topics;
using BE.Services.Interfaces;
using BE.Repositories.Interfaces;

namespace BE.Services
{
    public class TopicService : ITopicService
    {
        private readonly ITopicRepository _topicRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly ILogger<TopicService> _logger;

        public TopicService(
            ITopicRepository topicRepository, 
            ICourseRepository courseRepository,
            ILogger<TopicService> logger)
        {
            _topicRepository = topicRepository;
            _courseRepository = courseRepository;
            _logger = logger;
        }

        // === TOPIC CRUD ===
        public async Task<TopicResponseDto> CreateTopicAsync(CreateTopicDto topicDto, int userId)
        {
            _logger.LogInformation($"Creating topic for course {topicDto.CourseId} by user {userId}");

            // Verify user has access to the course
            var course = await _courseRepository.GetByIdAndUserIdAsync(topicDto.CourseId, userId);
            if (course == null)
            {
                _logger.LogWarning($"Course {topicDto.CourseId} not found or user {userId} doesn't have access");
                throw new UnauthorizedAccessException("Course not found or access denied");
            }

            // Validate parent topic if specified
            if (topicDto.ParentTopicId.HasValue)
            {
                var parentExists = await _topicRepository.BelongsToCourseAsync(topicDto.ParentTopicId.Value, topicDto.CourseId);
                if (!parentExists)
                {
                    _logger.LogWarning($"Parent topic {topicDto.ParentTopicId} not found in course {topicDto.CourseId}");
                    throw new ArgumentException("Invalid ParentTopicId");
                }
            }

            // Auto-assign order index if not provided
            var orderIndex = topicDto.OrderIndex == 0 ? 
                await _topicRepository.GetMaxOrderIndexAsync(topicDto.CourseId, topicDto.ParentTopicId) + 1 : 
                topicDto.OrderIndex;

            var topic = new Topic
            {
                CourseId = topicDto.CourseId,
                ParentTopicId = topicDto.ParentTopicId,
                Title = topicDto.Title,
                Description = topicDto.Description,
                Content = topicDto.Content,
                OrderIndex = orderIndex,
                EstimatedTimeMinutes = topicDto.EstimatedTimeMinutes,
                IsCompleted = false,
                Course = course
            };

            var createdTopic = await _topicRepository.CreateAsync(topic);
            var result = await _topicRepository.GetByIdWithDetailsAsync(createdTopic.Id);

            _logger.LogInformation($"Created topic {createdTopic.Id}: {createdTopic.Title}");
            return MapToResponseDto(result!);
        }

        public async Task<TopicResponseDto?> UpdateTopicAsync(int topicId, UpdateTopicDto topicDto, int userId)
        {
            _logger.LogInformation($"Updating topic {topicId} by user {userId}");

            var topic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
            if (topic == null || !await CanUserEditTopicAsync(userId, topicId))
            {
                _logger.LogWarning($"Topic {topicId} not found or user {userId} doesn't have access");
                return null;
            }

            // Update properties
            topic.Title = topicDto.Title;
            topic.Description = topicDto.Description;
            topic.Content = topicDto.Content;
            topic.OrderIndex = topicDto.OrderIndex;
            topic.EstimatedTimeMinutes = topicDto.EstimatedTimeMinutes;
            topic.IsCompleted = topicDto.IsCompleted;

            var updatedTopic = await _topicRepository.UpdateAsync(topic);
            
            _logger.LogInformation($"Updated topic {topicId}: {updatedTopic.Title}");
            return MapToResponseDto(updatedTopic);
        }

        public async Task<bool> DeleteTopicAsync(int topicId, int userId)
        {
            _logger.LogInformation($"Deleting topic {topicId} by user {userId}");

            if (!await CanUserEditTopicAsync(userId, topicId))
            {
                _logger.LogWarning($"User {userId} doesn't have permission to delete topic {topicId}");
                return false;
            }

            // Check if topic has child topics
            var hasChildren = await _topicRepository.HasChildTopicsAsync(topicId);
            if (hasChildren)
            {
                _logger.LogWarning($"Cannot delete topic {topicId} because it has child topics");
                throw new InvalidOperationException("Cannot delete topic that has child topics. Delete child topics first.");
            }

            var result = await _topicRepository.DeleteAsync(topicId);
            if (result)
            {
                _logger.LogInformation($"Deleted topic {topicId}");
            }
            
            return result;
        }

        public async Task<TopicResponseDto?> GetTopicByIdAsync(int topicId, int userId)
        {
            _logger.LogInformation($"Getting topic {topicId} for user {userId}");

            if (!await CanUserAccessTopicAsync(userId, topicId))
            {
                _logger.LogWarning($"Topic {topicId} not found or user {userId} doesn't have access");
                return null;
            }

            var topic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
            if (topic == null) return null;

            _logger.LogInformation($"Retrieved topic {topicId}: {topic.Title}");
            return MapToResponseDto(topic);
        }

        // === TOPIC RETRIEVAL ===
        public async Task<IEnumerable<TopicResponseDto>> GetTopicsByCourseIdAsync(int courseId, int userId)
        {
            _logger.LogInformation($"Getting topics for course {courseId} and user {userId}");

            // Verify user has access to the course
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                _logger.LogWarning($"Course {courseId} not found or user {userId} doesn't have access");
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.GetByCourseIdAsync(courseId);
            var topicDtos = topics.Select(MapToResponseDto).ToList();
            
            _logger.LogInformation($"Retrieved {topicDtos.Count} topics for course {courseId}");
            return topicDtos;
        }

        public async Task<IEnumerable<TopicResponseDto>> GetRootTopicsAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.GetRootTopicsAsync(courseId);
            return topics.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<TopicResponseDto>> GetChildTopicsAsync(int parentTopicId, int userId)
        {
            if (!await CanUserAccessTopicAsync(userId, parentTopicId))
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.GetChildTopicsAsync(parentTopicId);
            return topics.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<TopicResponseDto>> SearchTopicsAsync(string searchTerm, int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.SearchAsync(searchTerm, courseId);
            return topics.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<TopicResponseDto>> GetCompletedTopicsAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.GetCompletedTopicsAsync(courseId);
            return topics.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<TopicResponseDto>> GetIncompleteTopicsAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var topics = await _topicRepository.GetIncompleteTopicsAsync(courseId);
            return topics.Select(MapToResponseDto);
        }

        // === TOPIC MANAGEMENT ===
        public async Task<bool> MarkAsCompletedAsync(int topicId, int userId)
        {
            _logger.LogInformation($"Marking topic {topicId} as completed by user {userId}");

            if (!await CanUserEditTopicAsync(userId, topicId))
            {
                _logger.LogWarning($"User {userId} doesn't have permission to update topic {topicId}");
                return false;
            }

            var topic = await _topicRepository.GetByIdAsync(topicId);
            if (topic == null) return false;

            topic.IsCompleted = true;
            await _topicRepository.UpdateAsync(topic);

            _logger.LogInformation($"Marked topic {topicId} as completed");
            return true;
        }

        public async Task<bool> MarkAsIncompleteAsync(int topicId, int userId)
        {
            if (!await CanUserEditTopicAsync(userId, topicId))
            {
                return false;
            }

            var topic = await _topicRepository.GetByIdAsync(topicId);
            if (topic == null) return false;

            topic.IsCompleted = false;
            await _topicRepository.UpdateAsync(topic);

            return true;
        }

        public async Task<bool> ReorderTopicsAsync(Dictionary<int, int> topicOrderUpdates, int userId)
        {
            // Validate all topics belong to user's courses
            foreach (var topicId in topicOrderUpdates.Keys)
            {
                if (!await CanUserEditTopicAsync(userId, topicId))
                {
                    return false;
                }
            }

            return await _topicRepository.UpdateOrderIndexesAsync(topicOrderUpdates);
        }

        public async Task<TopicResponseDto> CloneTopicAsync(int topicId, int targetCourseId, int userId)
        {
            var sourceTopic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
            if (sourceTopic == null || !await CanUserAccessTopicAsync(userId, topicId))
            {
                throw new UnauthorizedAccessException("Source topic not found or access denied");
            }

            var targetCourse = await _courseRepository.GetByIdAndUserIdAsync(targetCourseId, userId);
            if (targetCourse == null)
            {
                throw new UnauthorizedAccessException("Target course not found or access denied");
            }

            var clonedTopic = new Topic
            {
                CourseId = targetCourseId,
                Title = $"{sourceTopic.Title} (Copy)",
                Description = sourceTopic.Description,
                Content = sourceTopic.Content,
                EstimatedTimeMinutes = sourceTopic.EstimatedTimeMinutes,
                OrderIndex = await _topicRepository.GetMaxOrderIndexAsync(targetCourseId) + 1,
                IsCompleted = false,
                Course = targetCourse
            };

            var created = await _topicRepository.CreateAsync(clonedTopic);
            var result = await _topicRepository.GetByIdWithDetailsAsync(created.Id);
            
            return MapToResponseDto(result!);
        }

        public async Task<bool> MoveTopicAsync(int topicId, int? newParentTopicId, int userId)
        {
            if (!await CanUserEditTopicAsync(userId, topicId))
            {
                return false;
            }

            var topic = await _topicRepository.GetByIdAsync(topicId);
            if (topic == null) return false;

            // Validate new parent if specified
            if (newParentTopicId.HasValue)
            {
                var parentValid = await _topicRepository.BelongsToCourseAsync(newParentTopicId.Value, topic.CourseId);
                if (!parentValid)
                {
                    throw new ArgumentException("Invalid new parent topic");
                }
            }

            topic.ParentTopicId = newParentTopicId;
            await _topicRepository.UpdateAsync(topic);

            return true;
        }

        // === ACCESS CONTROL ===
        public async Task<bool> CanUserAccessTopicAsync(int userId, int topicId)
        {
            var topic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
            if (topic?.Course == null) return false;

            return topic.Course.UserId == userId;
        }

        public async Task<bool> CanUserEditTopicAsync(int userId, int topicId)
        {
            // For now, same as access - could be different for read-only access in future
            return await CanUserAccessTopicAsync(userId, topicId);
        }

        public async Task<bool> IsTopicInUserCourseAsync(int userId, int topicId)
        {
            return await CanUserAccessTopicAsync(userId, topicId);
        }

        // === STATISTICS ===
        public async Task<TopicStatsDto> GetTopicStatsAsync(int topicId, int userId)
        {
            if (!await CanUserAccessTopicAsync(userId, topicId))
            {
                throw new UnauthorizedAccessException("Topic access denied");
            }

            var topic = await _topicRepository.GetByIdWithDetailsAsync(topicId);
            if (topic == null)
            {
                throw new ArgumentException("Topic not found");
            }

            var childTopicsCount = await _topicRepository.CountChildTopicsAsync(topicId);
            var completedChildTopics = topic.ChildTopics?.Count(ct => ct.IsCompleted) ?? 0;

            return new TopicStatsDto
            {
                TopicId = topicId,
                Title = topic.Title,
                EstimatedTimeMinutes = topic.EstimatedTimeMinutes,
                IsCompleted = topic.IsCompleted,
                ChildTopicsCount = childTopicsCount,
                CompletedChildTopicsCount = completedChildTopics,
                CompletionPercentage = childTopicsCount > 0 ? (double)completedChildTopics / childTopicsCount * 100 : 0,
                LastAccessedAt = null, // Would track in future
                ViewsCount = 0, // Would track in future
                TimeSpentMinutes = 0 // Would track in future
            };
        }

        public async Task<CourseTopicStatsDto> GetCourseTopicStatsAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                throw new UnauthorizedAccessException("Course access denied");
            }

            var totalTopics = await _topicRepository.CountTopicsInCourseAsync(courseId);
            var completedTopics = await _topicRepository.CountCompletedTopicsAsync(courseId);
            var totalTime = await _topicRepository.GetTotalEstimatedTimeAsync(courseId);
            var rootTopicsCount = (await _topicRepository.GetRootTopicsAsync(courseId)).Count();

            return new CourseTopicStatsDto
            {
                CourseId = courseId,
                CourseName = course.Title,
                TotalTopics = totalTopics,
                CompletedTopics = completedTopics,
                IncompleteTopics = totalTopics - completedTopics,
                CompletionPercentage = totalTopics > 0 ? (double)completedTopics / totalTopics * 100 : 0,
                TotalEstimatedTimeMinutes = totalTime,
                CompletedTimeMinutes = 0, // Would calculate based on completed topics
                RemainingTimeMinutes = totalTime,
                RootTopicsCount = rootTopicsCount,
                MaxDepthLevel = 0, // Would calculate hierarchy depth
                LastTopicCompletedAt = null // Would track completion times
            };
        }

        public async Task<double> GetTopicCompletionPercentageAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return 0;

            return await _topicRepository.GetCompletionPercentageAsync(courseId);
        }

        public async Task<int> GetEstimatedTimeRemainingAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null) return 0;

            var incompleteTopics = await _topicRepository.GetIncompleteTopicsAsync(courseId);
            return incompleteTopics.Sum(t => t.EstimatedTimeMinutes);
        }

        // === BULK OPERATIONS ===
        public async Task<bool> MarkMultipleTopicsAsCompletedAsync(IEnumerable<int> topicIds, int userId)
        {
            // Validate all topics belong to user
            foreach (var topicId in topicIds)
            {
                if (!await CanUserEditTopicAsync(userId, topicId))
                {
                    return false;
                }
            }

            return await _topicRepository.MarkMultipleAsCompletedAsync(topicIds);
        }

        public async Task<bool> DeleteMultipleTopicsAsync(IEnumerable<int> topicIds, int userId)
        {
            // Validate permissions and check for child topics
            foreach (var topicId in topicIds)
            {
                if (!await CanUserEditTopicAsync(userId, topicId))
                {
                    return false;
                }

                if (await _topicRepository.HasChildTopicsAsync(topicId))
                {
                    throw new InvalidOperationException($"Topic {topicId} has child topics and cannot be deleted");
                }
            }

            // Delete each topic
            foreach (var topicId in topicIds)
            {
                await _topicRepository.DeleteAsync(topicId);
            }

            return true;
        }

        public async Task<bool> BulkUpdateTopicsAsync(IEnumerable<BulkUpdateTopicDto> updates, int userId)
        {
            foreach (var update in updates)
            {
                if (!await CanUserEditTopicAsync(userId, update.TopicId))
                {
                    return false;
                }

                var topic = await _topicRepository.GetByIdAsync(update.TopicId);
                if (topic == null) continue;

                // Update only non-null properties
                if (!string.IsNullOrEmpty(update.Title))
                    topic.Title = update.Title;
                
                if (update.Description != null)
                    topic.Description = update.Description;
                
                if (update.OrderIndex.HasValue)
                    topic.OrderIndex = update.OrderIndex.Value;
                
                if (update.IsCompleted.HasValue)
                    topic.IsCompleted = update.IsCompleted.Value;
                
                if (update.EstimatedTimeMinutes.HasValue)
                    topic.EstimatedTimeMinutes = update.EstimatedTimeMinutes.Value;

                await _topicRepository.UpdateAsync(topic);
            }

            return true;
        }

        // === HIERARCHICAL OPERATIONS (Additional) ===
        public async Task<IEnumerable<TopicResponseDto>> GetTopicHierarchyAsync(int courseId, int userId)
        {
            var course = await _courseRepository.GetByIdAndUserIdAsync(courseId, userId);
            if (course == null)
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var rootTopics = await _topicRepository.GetRootTopicsAsync(courseId);
            return rootTopics.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<TopicResponseDto>> GetTopicPathAsync(int topicId, int userId)
        {
            if (!await CanUserAccessTopicAsync(userId, topicId))
            {
                return Enumerable.Empty<TopicResponseDto>();
            }

            var path = new List<Topic>();
            var currentTopic = await _topicRepository.GetByIdWithDetailsAsync(topicId);

            while (currentTopic != null)
            {
                path.Insert(0, currentTopic);
                currentTopic = currentTopic.ParentTopic;
            }

            return path.Select(MapToResponseDto);
        }

        public async Task<bool> ValidateTopicHierarchyAsync(int topicId, int? parentTopicId, int courseId)
        {
            if (!parentTopicId.HasValue) return true;

            // Check if parent exists and belongs to same course
            var parentValid = await _topicRepository.BelongsToCourseAsync(parentTopicId.Value, courseId);
            if (!parentValid) return false;

            // Check for circular reference (topic cannot be its own ancestor)
            var descendants = await _topicRepository.GetAllDescendantsAsync(topicId);
            return !descendants.Any(d => d.Id == parentTopicId.Value);
        }

        public async Task<int> GetNextOrderIndexAsync(int courseId, int? parentTopicId = null)
        {
            return await _topicRepository.GetMaxOrderIndexAsync(courseId, parentTopicId) + 1;
        }

        // === HELPER METHODS ===
        private static TopicResponseDto MapToResponseDto(Topic topic)
        {
            return new TopicResponseDto
            {
                Id = topic.Id,
                CourseId = topic.CourseId,
                ParentTopicId = topic.ParentTopicId,
                Title = topic.Title,
                Description = topic.Description,
                Content = topic.Content,
                OrderIndex = topic.OrderIndex,
                EstimatedTimeMinutes = topic.EstimatedTimeMinutes,
                IsCompleted = topic.IsCompleted,
                CourseName = topic.Course?.Title,
                ParentTopicTitle = topic.ParentTopic?.Title,
                ChildTopics = topic.ChildTopics?.Select(ct => new TopicResponseDto
                {
                    Id = ct.Id,
                    CourseId = ct.CourseId,
                    ParentTopicId = ct.ParentTopicId,
                    Title = ct.Title,
                    Description = ct.Description,
                    Content = ct.Content,
                    OrderIndex = ct.OrderIndex,
                    EstimatedTimeMinutes = ct.EstimatedTimeMinutes,
                    IsCompleted = ct.IsCompleted
                }).ToList()
            };
        }
    }
}