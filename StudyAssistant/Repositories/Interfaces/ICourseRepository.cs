using BE.Models;
using BE.DTOs.Courses;

namespace BE.Repositories.Interfaces
{
    /// <summary>
    /// Interface cho Course Repository
    /// Tác dụng: Truy cập dữ liệu course từ database
    /// </summary>
    public interface ICourseRepository
    {
        // === BASIC CRUD ===
        Task<Course> CreateAsync(Course course);
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int courseId);
        Task<Course?> GetByIdWithDetailsAsync(int courseId);
        Task<Course> UpdateAsync(Course course);
        Task<bool> DeleteAsync(int courseId);
        
        // === QUERIES ===
        Task<IEnumerable<Course>> GetByUserIdAsync(int userId);
        Task<IEnumerable<CourseHistoryDto>> GetUserCourseHistoryAsync(int userId);
        Task<IEnumerable<Course>> GetPublicCoursesAsync();
        Task<IEnumerable<Course>> SearchAsync(string searchTerm);
        Task<IEnumerable<Course>> SearchAsync(CourseSearchDto dto);
        Task<IEnumerable<Course>> GetFeaturedAsync(int count = 6);
        Task<IEnumerable<Course>> GetRecentAsync(int count = 10);
        
        // === SPECIFIC QUERIES ===
        Task<Course?> GetByIdAndUserIdAsync(int courseId, int userId);
        Task<Course?> GetPublicByIdAsync(int courseId);
        Task<bool> ExistsAsync(int courseId);
        Task<bool> IsPublicAsync(int courseId);
        
        // === STATISTICS ===
        Task<int> CountTopicsAsync(int courseId);
        Task<int> CountDocumentsAsync(int courseId);
        Task<int> CountQuizzesAsync(int courseId);
        
        // === UTILITY ===
        Task SaveChangesAsync();
    }
}