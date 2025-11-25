using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Courses
{
    public class CloneCourseDto
    {
        [Required]
        [MaxLength(255)]
        public required string NewTitle { get; set; }

        [MaxLength(2000)]
        public string? NewDescription { get; set; }

        [MaxLength(100)]
        public string? NewSubject { get; set; }

        public string? NewThumbnailUrl { get; set; }

        public bool MakePublic { get; set; } = false;
    }
}