namespace BE.DTOs.Courses
{
    public class WebPageContentDto
    {
        public required string Url { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Content { get; set; } = "";
        public bool Success { get; set; }
        public string? Error { get; set; }
        public DateTime ExtractedAt { get; set; }
    }
}
