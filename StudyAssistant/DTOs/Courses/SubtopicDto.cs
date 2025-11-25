namespace BE.DTOs.Courses
{
    public class SubtopicDto
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string? Content { get; set; }
        public int EstimatedTimeMinutes { get; set; }
    }
}