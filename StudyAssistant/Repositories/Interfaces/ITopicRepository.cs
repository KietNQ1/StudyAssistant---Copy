using BE.Models;

namespace BE.Repositories.Interfaces
{
    /// <summary>
    /// Interface cho Topic Repository
    /// Tác dụng: Truy cập dữ liệu topic từ database
    /// </summary>
    public interface ITopicRepository
    {
        // === BASIC CRUD ===
        Task<Topic> CreateAsync(Topic topic);
        Task<Topic?> GetByIdAsync(int topicId);
        Task<Topic?> GetByIdWithDetailsAsync(int topicId);
        Task<Topic> UpdateAsync(Topic topic);
        Task<bool> DeleteAsync(int topicId);
        
        // === QUERIES ===
        Task<IEnumerable<Topic>> GetByCourseIdAsync(int courseId);
        Task<IEnumerable<Topic>> GetByParentTopicIdAsync(int parentTopicId);
        Task<IEnumerable<Topic>> GetRootTopicsAsync(int courseId);
        Task<IEnumerable<Topic>> SearchAsync(string searchTerm, int courseId);
        Task<IEnumerable<Topic>> GetCompletedTopicsAsync(int courseId);
        Task<IEnumerable<Topic>> GetIncompleteTopicsAsync(int courseId);
        
        // === SPECIFIC QUERIES ===
        Task<Topic?> GetByIdAndCourseIdAsync(int topicId, int courseId);
        Task<bool> ExistsAsync(int topicId);
        Task<bool> HasChildTopicsAsync(int topicId);
        Task<bool> BelongsToCourseAsync(int topicId, int courseId);
        Task<bool> IsParentOfAsync(int parentTopicId, int childTopicId);
        
        // === HIERARCHICAL OPERATIONS ===
        Task<IEnumerable<Topic>> GetChildTopicsAsync(int parentTopicId);
        Task<IEnumerable<Topic>> GetAllDescendantsAsync(int parentTopicId);
        Task<Topic?> GetParentTopicAsync(int topicId);
        Task<IEnumerable<Topic>> GetSiblingsAsync(int topicId);
        Task<int> GetMaxOrderIndexAsync(int courseId, int? parentTopicId = null);
        
        // === STATISTICS ===
        Task<int> CountTopicsInCourseAsync(int courseId);
        Task<int> CountCompletedTopicsAsync(int courseId);
        Task<int> CountChildTopicsAsync(int parentTopicId);
        Task<double> GetCompletionPercentageAsync(int courseId);
        Task<int> GetTotalEstimatedTimeAsync(int courseId);
        
        // === BULK OPERATIONS ===
        Task<bool> UpdateOrderIndexesAsync(Dictionary<int, int> topicOrderUpdates);
        Task<bool> MarkMultipleAsCompletedAsync(IEnumerable<int> topicIds);
        Task<bool> DeleteTopicsInCourseAsync(int courseId);
        
        // === UTILITY ===
        Task SaveChangesAsync();
    }
}