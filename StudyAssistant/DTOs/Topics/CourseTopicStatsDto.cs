namespace BE.DTOs.Topics
{

    /// DTO để TRẢ VỀ THỐNG KÊ TỔNG QUAN về tất cả topics trong 1 course
    /// Cung cấp overview về progress, time estimation, và structure của course

    /// Sử dụng trong: GET /api/Topics/course/{courseId}/stats
    /// Dùng cho: Course dashboard, Progress overview, Learning plan
 
    public class CourseTopicStatsDto
    {
    
        /// ID của course được thống kê
       
        /// Identify course cụ thể
        public int CourseId { get; set; }


        /// Tên của course
        
        /// Hiển thị tên course trong báo cáo
        public required string CourseName { get; set; }


        /// Tổng số topics trong course (bao gồm cả sub-topics)

        /// Đếm ALL topics: root topics + child topics + grandchild topics...
        /// VD: Course có 3 root topics, mỗi topic có 2 sub-topics = 3 + 6 = 9 total
      
        public int TotalTopics { get; set; }

      
        /// Số topics đã hoàn thành
      
        /// Đếm topics có IsCompleted = true
        /// Dùng để tính CompletionPercentage
    
        public int CompletedTopics { get; set; }

     
        /// Số topics chưa hoàn thành

        /// = TotalTopics - CompletedTopics
        /// Cho biết còn bao nhiêu topics cần học
    
        public int IncompleteTopics { get; set; }

  
        /// Phần trăm hoàn thành overall của course

        /// = (CompletedTopics / TotalTopics) * 100
        /// VD: 7/10 topics completed = 70%
        /// Dùng cho progress bars, completion badges
   
        public double CompletionPercentage { get; set; }

  
        /// Tổng thời gian ước tính để hoàn thành toàn bộ course (phút)
   
        /// Sum của EstimatedTimeMinutes của tất cả topics
        /// Giúp student plan thời gian học overall
        /// VD: 10 topics × 30 phút = 300 phút (5 giờ)
    
        public int TotalEstimatedTimeMinutes { get; set; }


        /// Thời gian của các topics đã hoàn thành (phút)

        /// Sum EstimatedTimeMinutes của topics có IsCompleted = true
        /// Cho biết student đã "complete" bao nhiêu phút content

        public int CompletedTimeMinutes { get; set; }

        /// Thời gian còn lại để hoàn thành course (phút)
    
        /// = TotalEstimatedTimeMinutes - CompletedTimeMinutes
        /// VD: Còn 120 phút = "Còn 2 giờ để hoàn thành course"

        public int RemainingTimeMinutes { get; set; }

    
        /// Số topics gốc (root topics) trong course

        /// Đếm topics có ParentTopicId = null
        /// Cho biết structure cấp cao nhất của course
        /// VD: 5 root topics = course có 5 chương chính
 
        public int RootTopicsCount { get; set; }

      
        /// Độ sâu tối đa của topic hierarchy
      
        /// FUTURE FEATURE: Hiện tại = 0
        /// Tính depth của nested structure
        /// VD: Root > Level 1 > Level 2 = depth 3
        /// Dùng để analyze course complexity
    
        public int MaxDepthLevel { get; set; }


        /// Thời điểm hoàn thành topic gần nhất
  
        /// FUTURE FEATURE: Hiện tại = null
        /// Track khi student mark topic completed gần nhất
        /// VD: "Lần cuối hoàn thành topic: 2 ngày trước"
        /// Dùng để encourage continuous learning

        public DateTime? LastTopicCompletedAt { get; set; }
    }

    /*
     * USAGE EXAMPLES:
     * 
     * // 1. Course Progress Dashboard
     * <div className="course-dashboard">
     *   <div className="course-header">
     *     <h2>{courseStats.CourseName}</h2>
     *     <div className="overall-progress">
     *       <CircularProgress value={courseStats.CompletionPercentage} />
     *       <span>{courseStats.CompletionPercentage.toFixed(1)}% Hoàn thành</span>
     *     </div>
     *   </div>
     *   
     *   <div className="progress-details">
     *     // Topic progress
     *     <div className="topic-progress">
     *       <span>📚 Topics: {courseStats.CompletedTopics}/{courseStats.TotalTopics}</span>
     *       <span>⏳ Còn lại: {courseStats.IncompleteTopics} topics</span>
     *     </div>
     *     
     *     // Time estimation
     *     <div className="time-estimation">
     *       <span>⏱️ Tổng thời gian: {Math.floor(courseStats.TotalEstimatedTimeMinutes/60)}h {courseStats.TotalEstimatedTimeMinutes%60}m</span>
     *       <span>✅ Đã hoàn thành: {Math.floor(courseStats.CompletedTimeMinutes/60)}h {courseStats.CompletedTimeMinutes%60}m</span>
     *       <span>🔥 Còn lại: {Math.floor(courseStats.RemainingTimeMinutes/60)}h {courseStats.RemainingTimeMinutes%60}m</span>
     *     </div>
     *     
     *     // Structure info
     *     <div className="course-structure">
     *       <span>📖 Chương: {courseStats.RootTopicsCount}</span>
     *       <span>📊 Độ phức tạp: {getComplexityLevel(courseStats.MaxDepthLevel)}</span>
     *     </div>
     *     
     *     // Recent activity
     *     {courseStats.LastTopicCompletedAt && (
     *       <div className="recent-activity">
     *         <span>🎯 Hoạt động gần nhất: {formatTimeDiff(courseStats.LastTopicCompletedAt)}</span>
     *       </div>
     *     )}
     *   </div>
     * </div>
     * 
     * // 2. Generate learning recommendations
     * function generateLearningPlan(courseStats) {
     *   const recommendations = [];
     *   
     *   // Time-based recommendations
     *   const remainingHours = Math.floor(courseStats.RemainingTimeMinutes / 60);
     *   if (remainingHours <= 2) {
     *     recommendations.push("🚀 Gần hoàn thành! Cố gắng finish trong hôm nay");
     *   } else if (remainingHours <= 10) {
     *     recommendations.push("📅 Có thể hoàn thành trong tuần này");
     *   } else {
     *     recommendations.push("📚 Course dài, nên chia nhỏ ra học từng tuần");
     *   }
     *   
     *   // Progress-based recommendations
     *   if (courseStats.CompletionPercentage < 25) {
     *     recommendations.push("💪 Mới bắt đầu, hãy tập trung hoàn thành 1-2 topics/ngày");
     *   } else if (courseStats.CompletionPercentage > 75) {
     *     recommendations.push("🔥 Gần xong rồi! Push để finish strong");
     *   }
     *   
     *   // Structure-based recommendations
     *   const topicsPerRoot = Math.floor(courseStats.TotalTopics / courseStats.RootTopicsCount);
     *   if (topicsPerRoot > 5) {
     *     recommendations.push("📖 Course có structure phức tạp, nên học từng chương một");
     *   }
     *   
     *   return recommendations;
     * }
     * 
     * // 3. Compare with other courses
     * function compareCourseProgress(courseStats, allCoursesStats) {
     *   const avgCompletion = allCoursesStats.reduce((sum, course) => 
     *     sum + course.CompletionPercentage, 0) / allCoursesStats.length;
     *     
     *   return {
     *     isAboveAverage: courseStats.CompletionPercentage > avgCompletion,
     *     progressRank: allCoursesStats.filter(course => 
     *       course.CompletionPercentage < courseStats.CompletionPercentage).length + 1,
     *     totalCourses: allCoursesStats.length
     *   };
     * }
     * 
     * // 4. API call example
     * const courseStats = await fetch(`/api/Topics/course/123/stats`);
     * // Returns CourseTopicStatsDto với complete overview
     */
}