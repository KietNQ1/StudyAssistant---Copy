namespace BE.DTOs.Courses
{
    public class CourseSearchDto
    {
        public string? SearchTerm { get; set; }
        public string? Subject { get; set; }
        public bool? IsPublic { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "Title";
        public string SortOrder { get; set; } = "asc";
    }
}