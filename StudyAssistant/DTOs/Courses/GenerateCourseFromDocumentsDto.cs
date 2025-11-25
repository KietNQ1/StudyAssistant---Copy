namespace BE.DTOs.Courses
{
    public class GenerateCourseFromDocumentsDto
    {
        public List<int>? DocumentIds { get; set; }
        public List<string>? Urls { get; set; }
        public string? CourseName { get; set; }
        public string? UserGoal { get; set; }
    }

    public class CourseStructureResponse
    {
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseDescription { get; set; } = string.Empty;
        public List<TopicStructureDto> Topics { get; set; } = new();
    }

    public class TopicStructureDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int EstimatedTimeMinutes { get; set; }
        public List<SubtopicStructureDto>? Subtopics { get; set; }
    }

    public class SubtopicStructureDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int EstimatedTimeMinutes { get; set; }
    }
}
