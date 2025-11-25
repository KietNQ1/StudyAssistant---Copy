using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Topics
{
    
    /// DTO để CẬP NHẬT thông tin của topic đã tồn tại
    /// Chỉ chứa những fields được phép thay đổi

    /// Sử dụng: PUT /api/Topics/{id}
    /// Không cho phép thay đổi: ID, CourseId, ParentTopicId (immutable)
    /// Các field này được xác định khi tạo và không thể thay đổi về sau
  
    public class UpdateTopicDto
    {
       
        /// Tiêu đề mới của topic

        /// REQUIRED: Không được để trống, tối đa 255 ký tự
        /// Có thể thay đổi để cải thiện tên topic cho rõ ràng hơn
        /// VD: "Variables" → "Biến và Kiểu dữ liệu trong C#"
     
        [Required]
        [MaxLength(255)]
        public required string Title { get; set; }

      
        /// Mô tả mới của topic
      
        /// OPTIONAL: Có thể cập nhật mô tả để chi tiết hơn
        /// null = giữ nguyên mô tả cũ
        /// "" = xóa mô tả hiện tại
        /// "text" = thay thế mô tả mới
      
        public string? Description { get; set; }

 
        /// Nội dung mới của topic

        /// OPTIONAL: Cập nhật nội dung bài học
        /// Thường dùng khi:
        /// - Thêm ví dụ mới
        /// - Sửa lỗi trong nội dung
        /// - Cập nhật thông tin mới
    
        public string? Content { get; set; }

    
        /// Thứ tự mới của topic

        /// Dùng để sắp xếp lại topic trong course/parent
        /// VD: Di chuyển topic từ vị trí 5 lên vị trí 2
        /// Frontend có thể dùng drag & drop để thay đổi OrderIndex
   
        public int OrderIndex { get; set; } = 0;

     
        /// Thời gian ước tính mới (phút)

        /// Cập nhật estimate khi:
        /// - Phát hiện estimate cũ không chính xác
        /// - Thêm/bớt nội dung trong topic
        /// - Feedback từ students về thời gian thực tế
  
        public int EstimatedTimeMinutes { get; set; } = 0;

  
        /// Trạng thái hoàn thành của topic
 
        /// true = topic đã hoàn thành
        /// false = topic chưa hoàn thành
 
        /// Thường được set bởi student khi:
        /// - Đọc xong nội dung
        /// - Làm xong exercises
        /// - Hiểu rõ knowledge points
        /// 
        /// Có thể được admin/teacher reset về false nếu cần học lại
      
        public bool IsCompleted { get; set; } = false;
    }

    /*
     * USAGE EXAMPLE:
     * 
     * // Update topic title và mark completed
     * var updateDto = new UpdateTopicDto 
     * {
     *     Title = "Biến và Kiểu dữ liệu nâng cao",  // Tên mới rõ ràng hơn
     *     Description = "Học sâu về biến, bao gồm nullable types",
     *     Content = "<h1>Updated content...</h1>",
     *     OrderIndex = 3,                          // Di chuyển xuống vị trí 3
     *     EstimatedTimeMinutes = 60,               // Tăng từ 45 lên 60 phút
     *     IsCompleted = true                       // Mark là đã hoàn thành
     * };
     * 
     * PUT /api/Topics/123
     * Body: updateDto
     * 
     * // Chỉ mark completed (giữ nguyên fields khác)
     * var markCompletedDto = new UpdateTopicDto 
     * {
     *     Title = existingTopic.Title,             // Giữ nguyên
     *     Description = existingTopic.Description, // Giữ nguyên  
     *     Content = existingTopic.Content,         // Giữ nguyên
     *     OrderIndex = existingTopic.OrderIndex,   // Giữ nguyên
     *     EstimatedTimeMinutes = existingTopic.EstimatedTimeMinutes,
     *     IsCompleted = true                       // Chỉ thay đổi cái này
     * };
     */
}