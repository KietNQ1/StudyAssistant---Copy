using BE.Models;
using BE.DTOs.Topics;

namespace BE.Services.Interfaces
{
    /// <summary>
    /// Interface cho Topic Service
    /// Tác dụng: Quản lý topics - tạo, cập nhật, xóa, tìm kiếm
    /// </summary>
    public interface ITopicService
    {
        // === TOPIC CRUD ===
        Task<TopicResponseDto> CreateTopicAsync(CreateTopicDto topicDto, int userId);
        Task<TopicResponseDto?> UpdateTopicAsync(int topicId, UpdateTopicDto topicDto, int userId);
        Task<bool> DeleteTopicAsync(int topicId, int userId);
        Task<TopicResponseDto?> GetTopicByIdAsync(int topicId, int userId);
        
        // === TOPIC RETRIEVAL ===
        Task<IEnumerable<TopicResponseDto>> GetTopicsByCourseIdAsync(int courseId, int userId);
        Task<IEnumerable<TopicResponseDto>> GetRootTopicsAsync(int courseId, int userId);
        Task<IEnumerable<TopicResponseDto>> GetChildTopicsAsync(int parentTopicId, int userId);
        Task<IEnumerable<TopicResponseDto>> SearchTopicsAsync(string searchTerm, int courseId, int userId);
        Task<IEnumerable<TopicResponseDto>> GetCompletedTopicsAsync(int courseId, int userId);
        Task<IEnumerable<TopicResponseDto>> GetIncompleteTopicsAsync(int courseId, int userId);
        
        // === TOPIC MANAGEMENT ===
        Task<bool> MarkAsCompletedAsync(int topicId, int userId);
        Task<bool> MarkAsIncompleteAsync(int topicId, int userId);
        Task<bool> ReorderTopicsAsync(Dictionary<int, int> topicOrderUpdates, int userId);
        Task<TopicResponseDto> CloneTopicAsync(int topicId, int targetCourseId, int userId);
        Task<bool> MoveTopicAsync(int topicId, int? newParentTopicId, int userId);
        
        // === HIERARCHICAL OPERATIONS ===
        Task<IEnumerable<TopicResponseDto>> GetTopicHierarchyAsync(int courseId, int userId);
        Task<IEnumerable<TopicResponseDto>> GetTopicPathAsync(int topicId, int userId);
        Task<bool> ValidateTopicHierarchyAsync(int topicId, int? parentTopicId, int courseId);
        Task<int> GetNextOrderIndexAsync(int courseId, int? parentTopicId = null);
        
        // === ACCESS CONTROL ===
        Task<bool> CanUserAccessTopicAsync(int userId, int topicId);
        Task<bool> CanUserEditTopicAsync(int userId, int topicId);
        Task<bool> IsTopicInUserCourseAsync(int userId, int topicId);
        
        // === TOPIC STATISTICS ===
        Task<TopicStatsDto> GetTopicStatsAsync(int topicId, int userId);
        Task<CourseTopicStatsDto> GetCourseTopicStatsAsync(int courseId, int userId);
        Task<double> GetTopicCompletionPercentageAsync(int courseId, int userId);
        Task<int> GetEstimatedTimeRemainingAsync(int courseId, int userId);
        
        // === BULK OPERATIONS ===
        Task<bool> MarkMultipleTopicsAsCompletedAsync(IEnumerable<int> topicIds, int userId);
        Task<bool> DeleteMultipleTopicsAsync(IEnumerable<int> topicIds, int userId);
        Task<bool> BulkUpdateTopicsAsync(IEnumerable<BulkUpdateTopicDto> updates, int userId);
    }
}