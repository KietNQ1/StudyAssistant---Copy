using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Topics
{
    /// <summary>
    /// DTO để TẠO MỚI topic trong hệ thống
    /// Chứa tất cả thông tin cần thiết để tạo 1 topic mới
    /// </summary>
    /// <remarks>
    /// Sử dụng: POST /api/Topics
    /// Example: Tạo topic "Biến và Kiểu dữ liệu" trong course "Lập trình C#"
    /// </remarks>
    public class CreateTopicDto
    {
        /// <summary>
        /// ID của Course mà topic này thuộc về
        /// </summary>
        /// <remarks>
        /// REQUIRED: Topic phải thuộc về 1 course cụ thể
        /// System sẽ validate user có quyền truy cập course này không
        /// </remarks>
        [Required]
        public int CourseId { get; set; }

        /// <summary>
        /// ID của Parent Topic (nếu đây là sub-topic)
        /// </summary>
        /// <remarks>
        /// OPTIONAL: null = topic gốc, có giá trị = sub-topic
        /// Cho phép tạo cấu trúc phân cấp: Topic cha → Topic con → Topic cháu
        /// VD: "Lập trình C#" → "Biến" → "Biến số nguyên"
        /// </remarks>
        public int? ParentTopicId { get; set; }

        /// <summary>
        /// Tiêu đề của topic
        /// </summary>
        /// <remarks>
        /// REQUIRED: Không được để trống, tối đa 255 ký tự
        /// Nên đặt tên ngắn gọn, dễ hiểu: "Vòng lặp For", "Hàm và Method"
        /// </remarks>
        [Required]
        [MaxLength(255)]
        public required string Title { get; set; }

        /// <summary>
        /// Mô tả ngắn về topic này
        /// </summary>
        /// <remarks>
        /// OPTIONAL: Mô tả chi tiết hơn về nội dung topic
        /// VD: "Học cách sử dụng vòng lặp for để lặp qua mảng"
        /// </remarks>
        public string? Description { get; set; }

        /// <summary>
        /// Nội dung chi tiết của topic (có thể là HTML/Markdown)
        /// </summary>
        /// <remarks>
        /// OPTIONAL: Nội dung bài học đầy đủ, có thể chứa:
        /// - Text giải thích
        /// - Code examples
        /// - Links tài liệu tham khảo
        /// </remarks>
        public string? Content { get; set; }

        /// <summary>
        /// Thứ tự sắp xếp topic trong course/parent
        /// </summary>
        /// <remarks>
        /// DEFAULT: 0 (system sẽ auto-assign vào cuối)
        /// Số nhỏ hơn = hiển thị trước
        /// VD: 1="Giới thiệu", 2="Cú pháp cơ bản", 3="Biến"
        /// </remarks>
        public int OrderIndex { get; set; } = 0;

        /// <summary>
        /// Thời gian ước tính để hoàn thành topic này (phút)
        /// </summary>
        /// <remarks>
        /// DEFAULT: 0
        /// Giúp student estimate thời gian học
        /// VD: 30 = "Cần 30 phút để học xong topic này"
        /// </remarks>
        public int EstimatedTimeMinutes { get; set; } = 0;
    }

    /* 
     * USAGE EXAMPLE:
     * 
     * var createDto = new CreateTopicDto 
     * {
     *     CourseId = 1,                           // Course "Lập trình C#"
     *     ParentTopicId = null,                   // Topic gốc
     *     Title = "Biến và Kiểu dữ liệu",        // Tiêu đề
     *     Description = "Học về cách khai báo và sử dụng biến",
     *     Content = "<h1>Biến trong C#</h1><p>Biến là...</p>",
     *     OrderIndex = 2,                         // Topic thứ 2 trong course
     *     EstimatedTimeMinutes = 45               // Cần 45 phút để học
     * };
     * 
     * POST /api/Topics
     * Body: createDto
     */
}