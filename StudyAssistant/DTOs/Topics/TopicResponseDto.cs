namespace BE.DTOs.Topics
{
    /// <summary>
    /// DTO để TRẢ VỀ dữ liệu topic cho client
    /// Chứa đầy đủ thông tin topic + các thông tin liên quan (navigation properties)
    /// </summary>
    /// <remarks>
    /// Sử dụng trong: GET /api/Topics/{id}, GET /api/Topics/by-course/{courseId}
    /// Khác với Entity: có thêm CourseName, ParentTopicTitle, ChildTopics để hiển thị
    /// </remarks>
    public class TopicResponseDto
    {
        /// <summary>
        /// ID duy nhất của topic
        /// </summary>
        /// <remarks>Primary key, dùng để identify topic</remarks>
        public int Id { get; set; }

        /// <summary>
        /// ID của course mà topic này thuộc về
        /// </summary>
        /// <remarks>Foreign key đến Course table</remarks>
        public int CourseId { get; set; }

        /// <summary>
        /// ID của parent topic (nếu đây là sub-topic)
        /// </summary>
        /// <remarks>
        /// null = topic gốc (root topic)
        /// có giá trị = sub-topic, tạo cấu trúc phân cấp
        /// </remarks>
        public int? ParentTopicId { get; set; }

        /// <summary>
        /// Tiêu đề của topic
        /// </summary>
        /// <remarks>Tên hiển thị chính của topic</remarks>
        public required string Title { get; set; }

        /// <summary>
        /// Mô tả ngắn về topic
        /// </summary>
        /// <remarks>Optional, dùng để preview hoặc tooltip</remarks>
        public string? Description { get; set; }

        /// <summary>
        /// Nội dung chi tiết của topic
        /// </summary>
        /// <remarks>
        /// Có thể chứa HTML/Markdown cho rich content
        /// Là phần chính của bài học
        /// </remarks>
        public string? Content { get; set; }

        /// <summary>
        /// Thứ tự sắp xếp trong course/parent
        /// </summary>
        /// <remarks>Số nhỏ hơn hiển thị trước, dùng cho sorting</remarks>
        public int OrderIndex { get; set; }

        /// <summary>
        /// Thời gian ước tính để hoàn thành (phút)
        /// </summary>
        /// <remarks>Giúp student plan thời gian học</remarks>
        public int EstimatedTimeMinutes { get; set; }

        /// <summary>
        /// Trạng thái hoàn thành của topic
        /// </summary>
        /// <remarks>
        /// true = đã học xong, false = chưa học xong
        /// Dùng để track progress và hiển thị checkmark
        /// </remarks>
        public bool IsCompleted { get; set; }

        // === NAVIGATION PROPERTIES (computed fields) ===
        
        /// <summary>
        /// Tên của course (joined data)
        /// </summary>
        /// <remarks>
        /// Không có trong Entity, được join từ Course table
        /// Dùng để hiển thị breadcrumb: "Course Name > Topic Name"
        /// </remarks>
        public string? CourseName { get; set; }

        /// <summary>
        /// Tên của parent topic (joined data)
        /// </summary>
        /// <remarks>
        /// Không có trong Entity, được join từ Topic table
        /// Dùng để hiển thị hierarchy: "Parent Topic > Current Topic"
        /// </remarks>
        public string? ParentTopicTitle { get; set; }

        /// <summary>
        /// Danh sách các child topics (sub-topics)
        /// </summary>
        /// <remarks>
        /// LAZY LOADED: chỉ load khi cần thiết
        /// Dùng để hiển thị tree view, collapsible menu
        /// Recursive structure: ChildTopics có thể có ChildTopics của chúng
        /// 
        /// VD Tree structure:
        /// - Lập trình C# (parent)
        ///   - Biến và Kiểu dữ liệu (child level 1)
        ///     - Biến số nguyên (child level 2)
        ///     - Biến chuỗi (child level 2)
        ///   - Vòng lặp (child level 1)
        /// </remarks>
        public List<TopicResponseDto>? ChildTopics { get; set; }
    }

    /*
     * FRONTEND USAGE EXAMPLES:
     * 
     * // 1. Hiển thị breadcrumb navigation
     * <nav>
     *   <span>{topic.CourseName}</span> > 
     *   <span>{topic.ParentTopicTitle}</span> > 
     *   <span>{topic.Title}</span>
     * </nav>
     * 
     * // 2. Hiển thị topic card với progress
     * <div className="topic-card">
     *   <h3>{topic.Title}</h3>
     *   <p>{topic.Description}</p>
     *   <span>⏱️ {topic.EstimatedTimeMinutes} phút</span>
     *   {topic.IsCompleted && <span>✅ Đã hoàn thành</span>}
     * </div>
     * 
     * // 3. Hiển thị tree view với child topics
     * function TopicTree({ topic }) {
     *   return (
     *     <div>
     *       <div className={topic.IsCompleted ? 'completed' : 'incomplete'}>
     *         {topic.Title}
     *       </div>
     *       {topic.ChildTopics?.map(child => 
     *         <TopicTree key={child.Id} topic={child} />
     *       )}
     *     </div>
     *   );
     * }
     * 
     * // 4. Calculate total estimated time
     * function getTotalTime(topic) {
     *   let total = topic.EstimatedTimeMinutes;
     *   topic.ChildTopics?.forEach(child => {
     *     total += getTotalTime(child);  // Recursive
     *   });
     *   return total;
     * }
     */
}