namespace BE.DTOs.Courses
{
    public class CourseDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }  

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ThumbnailUrl { get; set; }

        public string? Subject { get; set; }

        public bool IsPublic { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? AuthorName { get; set; }       
        public string? AuthorAvatarUrl { get; set; }   
    }
}
