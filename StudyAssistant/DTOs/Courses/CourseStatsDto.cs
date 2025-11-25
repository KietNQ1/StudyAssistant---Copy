namespace BE.DTOs.Courses
{
    public class CourseStatsDto
    {
        public int CourseId { get; set; }
        public int TotalEnrollments { get; set; }
        public int ActiveLearners { get; set; }
        public int CompletionCount { get; set; }
        public double CompletionRate { get; set; }
        public double AverageRating { get; set; }
        public int TotalTopics { get; set; }
        public int TotalDocuments { get; set; }
        public int TotalQuizzes { get; set; }
        public DateTime LastActivity { get; set; }
    }
}
