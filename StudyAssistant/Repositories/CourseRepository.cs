using Microsoft.EntityFrameworkCore;
using BE.Data;
using BE.Models;
using BE.DTOs.Courses;
using BE.Repositories.Interfaces;

namespace BE.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // === BASIC CRUD ===
        public async Task<Course> CreateAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int courseId)
        {
            return await _context.Courses.FindAsync(courseId);
        }

        public async Task<Course?> GetByIdWithDetailsAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Topics)
                .Include(c => c.Documents)
                .Include(c => c.Quizzes)
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            course.UpdatedAt = DateTime.UtcNow;
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> DeleteAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        // === QUERIES ===
        public async Task<IEnumerable<Course>> GetByUserIdAsync(int userId)
        {
            return await _context.Courses
                .Where(c => c.UserId == userId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseHistoryDto>> GetUserCourseHistoryAsync(int userId)
        {
            return await _context.Courses
                .Where(c => c.UserId == userId)
                .Select(c => new CourseHistoryDto
                {
                    Name = c.Title,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<Course>> GetPublicCoursesAsync()
        {
            return await _context.Courses
                .Where(c => c.IsPublic)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Course>> SearchAsync(string searchTerm)
        {
            var query = _context.Courses.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm) || 
                                        (c.Description != null && c.Description.Contains(searchTerm)));
            }

            return await query.Where(c => c.IsPublic).ToListAsync();
        }

        public async Task<IEnumerable<Course>> SearchAsync(CourseSearchDto searchDto)
        {
            var query = _context.Courses.AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchDto.SearchTerm) || 
                                        (c.Description != null && c.Description.Contains(searchDto.SearchTerm)));
            }

            if (!string.IsNullOrEmpty(searchDto.Subject))
            {
                query = query.Where(c => c.Subject != null && c.Subject.Contains(searchDto.Subject));
            }

            if (searchDto.IsPublic.HasValue)
            {
                query = query.Where(c => c.IsPublic == searchDto.IsPublic.Value);
            }
            else
            {
                // Default: only show public courses if not specified
                query = query.Where(c => c.IsPublic);
            }

            // Apply sorting
            query = searchDto.SortBy?.ToLower() switch
            {
                "title" => searchDto.SortOrder?.ToLower() == "desc" 
                    ? query.OrderByDescending(c => c.Title)
                    : query.OrderBy(c => c.Title),
                "createdat" => searchDto.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.CreatedAt)
                    : query.OrderBy(c => c.CreatedAt),
                "updatedat" => searchDto.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.UpdatedAt)
                    : query.OrderBy(c => c.UpdatedAt),
                _ => query.OrderBy(c => c.Title) // Default sort
            };

            // Apply pagination
            var skip = (searchDto.Page - 1) * searchDto.PageSize;
            query = query.Skip(skip).Take(searchDto.PageSize);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetFeaturedAsync(int count = 6)
        {
            return await _context.Courses
                .Where(c => c.IsPublic)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetRecentAsync(int count = 10)
        {
            return await _context.Courses
                .Where(c => c.IsPublic)
                .OrderByDescending(c => c.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        // === SPECIFIC QUERIES ===
        public async Task<Course?> GetByIdAndUserIdAsync(int courseId, int userId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.UserId == userId);
        }

        public async Task<Course?> GetPublicByIdAsync(int courseId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.IsPublic);
        }

        public async Task<bool> ExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }

        public async Task<bool> IsPublicAsync(int courseId)
        {
            return await _context.Courses
                .Where(c => c.Id == courseId)
                .Select(c => c.IsPublic)
                .FirstOrDefaultAsync();
        }

        // === STATISTICS ===
        public async Task<int> CountTopicsAsync(int courseId)
        {
            return await _context.Topics.CountAsync(t => t.CourseId == courseId);
        }

        public async Task<int> CountDocumentsAsync(int courseId)
        {
            return await _context.Documents.CountAsync(d => d.CourseId == courseId);
        }

        public async Task<int> CountQuizzesAsync(int courseId)
        {
            return await _context.Quizzes.CountAsync(q => q.CourseId == courseId);
        }

        // === UTILITY ===
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}