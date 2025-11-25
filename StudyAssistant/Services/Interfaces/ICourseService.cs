using BE.Models;
using BE.DTOs.Courses;

namespace BE.Services.Interfaces
{
    /// <summary>
    /// Interface cho Course Service
    /// Tác dụng: Quản lý courses - tạo, cập nhật, xóa, tìm kiếm
    /// </summary>
    public interface ICourseService
    {
        // === COURSE CRUD ===
        Task<Course> CreateCourseAsync(CreateCourseDto courseDto, int userId);
        Task<Course> UpdateCourseAsync(int courseId, UpdateCourseDto courseDto, int userId);
        Task<bool> DeleteCourseAsync(int courseId, int userId);
        Task<Course?> GetCourseByIdAsync(int courseId);
        Task<IEnumerable<Course>> GetAllCoursesAsync();

        // === COURSE RETRIEVAL ===
        Task<IEnumerable<Course>> GetUserCoursesAsync(int userId);
        Task<IEnumerable<CourseHistoryDto>> GetUserCourseHistoryAsync(int userId);
        Task<IEnumerable<Course>> GetPublicCoursesAsync();
        Task<IEnumerable<Course>> SearchCoursesAsync(string searchTerm);
        Task<IEnumerable<Course>> SearchCoursesAsync(CourseSearchDto searchDto);
        Task<IEnumerable<Course>> GetFeaturedCoursesAsync();
        Task<IEnumerable<Course>> GetRecentCoursesAsync(int days = 30);
        
        // === COURSE MANAGEMENT ===
        Task<bool> PublishCourseAsync(int courseId, int userId);
        Task<bool> UnpublishCourseAsync(int courseId, int userId);
        Task<Course> CloneCourseAsync(int courseId, CloneCourseDto cloneDto, int userId);
        Task<bool> ArchiveCourseAsync(int courseId, int userId);
        
        // === ACCESS CONTROL ===
        Task<bool> CanUserAccessCourseAsync(int userId, int courseId);
        Task<bool> CanUserEditCourseAsync(int userId, int courseId);
        Task<bool> IsCoursePlacementAsync(int courseId);
        
        // === COURSE STATISTICS ===
        Task<CourseStatsDto> GetCourseStatsAsync(int courseId);
        Task<int> GetTotalEnrollmentsAsync(int courseId);
        Task<double> GetAverageRatingAsync(int courseId);

        // === AI COURSE GENERATION ===
        Task<Course> GenerateCourseFromDocumentsAsync(GenerateCourseFromDocumentsDto dto, int userId);
    }
}