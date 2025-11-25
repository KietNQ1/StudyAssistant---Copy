using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Courses
{
    public class UpdateCourseDto
    {
        [MaxLength(255)]
        public string? Title { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Subject { get; set; }

        public string? ThumbnailUrl { get; set; }

        public bool? IsPublic { get; set; }
    }
}