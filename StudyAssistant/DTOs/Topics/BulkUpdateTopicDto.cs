using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Topics
{
    /// <summary>
    /// DTO để CẬP NHẬT HÀNG LOẠT nhiều topics cùng lúc
    /// Cho phép partial update - chỉ những fields != null mới được cập nhật
    /// </summary>
    /// <remarks>
    /// Sử dụng trong: PUT /api/Topics/bulk
    /// Body: Array&lt;BulkUpdateTopicDto&gt;
    /// 
    /// Use cases:
    /// - Drag & drop reordering (thay đổi OrderIndex của nhiều topics)
    /// - Bulk mark completed (đánh dấu hoàn thành nhiều topics)
    /// - Batch rename/reorganize (cập nhật title/description nhiều topics)
    /// - Mass time adjustment (điều chỉnh estimated time hàng loạt)
    /// </remarks>
    public class BulkUpdateTopicDto
    {
 
        /// ID của topic cần cập nhật

     
        /// REQUIRED: Xác định topic nào cần update
        /// System sẽ validate user có quyền edit topic này không
    
        [Required]
        public int TopicId { get; set; }
     
        /// Tiêu đề mới của topic (optional)
        /// NULLABLE: null = giữ nguyên title hiện tại
        /// string = update title mới
        /// Use case: Bulk rename topics cho consistent naming
        /// VD: "Topic 1" → "1. Giới thiệu", "Topic 2" → "2. Cài đặt"...
     
        [MaxLength(255)]
        public string? Title { get; set; }
        
  
        /// Mô tả mới của topic (optional)
       
        /// NULLABLE: null = giữ nguyên description hiện tại
        /// string = update description mới
        /// "" = xóa description
        /// Use case: Add standard description format cho tất cả topics 
        public string? Description { get; set; }
        

        /// Thứ tự mới của topic (optional)

        /// NULLABLE: null = giữ nguyên OrderIndex hiện tại
        /// int = update OrderIndex mới

        /// Use case: Drag & drop reordering trong frontend
        /// VD: User kéo topic từ vị trí 5 lên vị trí 2
        /// → Cần update OrderIndex của nhiều topics để maintain order
     
        public int? OrderIndex { get; set; }
        
  
        /// Trạng thái hoàn thành mới (optional)

        /// NULLABLE: null = giữ nguyên IsCompleted hiện tại
        /// true = mark topic completed
        /// false = mark topic incomplete
 
        /// Use case: Bulk completion operations
        /// - "Mark tất cả topics trong chapter này là completed"
        /// - "Reset tất cả topics để học lại từ đầu"
     
        public bool? IsCompleted { get; set; }
        
 
        /// Thời gian ước tính mới (optional)
    
        
        /// NULLABLE: null = giữ nguyên EstimatedTimeMinutes hiện tại
        /// int = update thời gian mới
 
        /// Use case: Bulk time adjustment
        /// - Tất cả topics cơ bản: 30 phút
        /// - Tất cả topics nâng cao: 60 phút
        /// - Adjust based on real feedback từ students

        public int? EstimatedTimeMinutes { get; set; }
    }

    /*
     * USAGE EXAMPLES:
     * 
     * // 1. Drag & Drop Reordering
     * // User kéo topic 15 từ position 4 lên position 1
     * // Cần update OrderIndex của topics bị ảnh hưởng
     * const reorderUpdates = [
     *   { TopicId: 15, OrderIndex: 1 },        // Topic được kéo
     *   { TopicId: 12, OrderIndex: 2 },        // Topics khác shift down
     *   { TopicId: 13, OrderIndex: 3 },
     *   { TopicId: 14, OrderIndex: 4 }
     * ];
     * 
     * await fetch('/api/Topics/bulk', {
     *   method: 'PUT',
     *   headers: { 'Content-Type': 'application/json' },
     *   body: JSON.stringify(reorderUpdates)
     * });
     * 
     * // 2. Bulk Mark Completed
     * // User chọn nhiều topics và mark completed cùng lúc
     * const completeMultiple = selectedTopicIds.map(id => ({
     *   TopicId: id,
     *   IsCompleted: true
     *   // Các fields khác = null → không thay đổi
     * }));
     * 
     * await bulkUpdateTopics(completeMultiple);
     * 
     * // 3. Batch Rename with Numbering
     * // Admin muốn rename tất cả topics trong course theo pattern
     * const renameUpdates = [
     *   { TopicId: 101, Title: "1. Giới thiệu về C#" },
     *   { TopicId: 102, Title: "2. Cài đặt môi trường" },
     *   { TopicId: 103, Title: "3. Hello World program" },
     *   { TopicId: 104, Title: "4. Biến và kiểu dữ liệu" }
     * ];
     * 
     * await bulkUpdateTopics(renameUpdates);
     * 
     * // 4. Time Standardization
     * // Chuẩn hóa thời gian ước tính theo category
     * const basicTopics = [101, 102, 103];
     * const advancedTopics = [201, 202, 203];
     * 
     * const timeUpdates = [
     *   ...basicTopics.map(id => ({ TopicId: id, EstimatedTimeMinutes: 30 })),
     *   ...advancedTopics.map(id => ({ TopicId: id, EstimatedTimeMinutes: 60 }))
     * ];
     * 
     * await bulkUpdateTopics(timeUpdates);
     * 
     * // 5. Complex Reorganization
     * // Bulk update nhiều fields cùng lúc
     * const reorganizeUpdates = [
     *   {
     *     TopicId: 101,
     *     Title: "🎯 Mục tiêu học tập",        // New title
     *     Description: "Xác định mục tiêu học C#",  // New description
     *     OrderIndex: 1,                           // New position
     *     EstimatedTimeMinutes: 15                 // New time
     *     // IsCompleted không set → giữ nguyên
     *   },
     *   {
     *     TopicId: 102,
     *     OrderIndex: 2,                           // Chỉ thay đổi position
     *     IsCompleted: true                        // Mark completed
     *     // Title, Description, EstimatedTime giữ nguyên
     *   }
     * ];
     * 
     * await bulkUpdateTopics(reorganizeUpdates);
     * 
     * // 6. Frontend Integration Example
     * function handleBulkReorder(draggedTopicId, newPosition) {
     *   const updates = calculateReorderUpdates(draggedTopicId, newPosition);
     *   
     *   // Optimistic UI update
     *   setTopics(prevTopics => reorderTopics(prevTopics, updates));
     *   
     *   // API call
     *   bulkUpdateTopics(updates)
     *     .catch(() => {
     *       // Revert on error
     *       setTopics(originalTopics);
     *       showError("Không thể reorder topics");
     *     });
     * }
     * 
     * // 7. Performance Benefits
     * // ❌ BAD: Multiple individual API calls
     * for (const topicId of selectedTopicIds) {
     *   await fetch(`/api/Topics/${topicId}`, {
     *     method: 'PUT',
     *     body: JSON.stringify({ ...existingData, IsCompleted: true })
     *   });
     * }
     * // → 10 topics = 10 HTTP requests = slow
     * 
     * // ✅ GOOD: Single bulk API call
     * const updates = selectedTopicIds.map(id => ({ TopicId: id, IsCompleted: true }));
     * await fetch('/api/Topics/bulk', {
     *   method: 'PUT',
     *   body: JSON.stringify(updates)
     * });
     * // → 10 topics = 1 HTTP request = fast
     */
}