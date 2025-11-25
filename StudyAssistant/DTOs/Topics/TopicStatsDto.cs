namespace BE.DTOs.Topics
{
    /// <summary>
    /// DTO để TRẢ VỀ THỐNG KÊ CHI TIẾT của 1 topic cụ thể
    /// Chứa các metrics về learning progress, time tracking, và engagement
    /// </summary>
    /// <remarks>
    /// Sử dụng trong: GET /api/Topics/{id}/stats
    /// Dùng cho: Analytics dashboard, Progress tracking, Learning insights
    /// </remarks>
    public class TopicStatsDto
    {
        /// <summary>
        /// ID của topic được thống kê
        /// </summary>
        /// <remarks>Primary identifier cho topic này</remarks>
        public int TopicId { get; set; }

        /// <summary>
        /// Tên topic để hiển thị
        /// </summary>
        /// <remarks>Để identify topic trong reports</remarks>
        public required string Title { get; set; }

        /// <summary>
        /// Thời gian ước tính ban đầu (phút)
        /// </summary>
        /// <remarks>
        /// Thời gian dự kiến để hoàn thành topic này
        /// So sánh với TimeSpentMinutes để đánh giá accuracy
        /// </remarks>
        public int EstimatedTimeMinutes { get; set; }

        /// <summary>
        /// Trạng thái hoàn thành hiện tại
        /// </summary>
        /// <remarks>
        /// true = student đã mark topic này là completed
        /// false = chưa hoàn thành
        /// </remarks>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Tổng số sub-topics (child topics)
        /// </summary>
        /// <remarks>
        /// Đếm tất cả child topics của topic này
        /// VD: Topic "Biến" có 5 sub-topics như "int", "string", "bool"...
        /// </remarks>
        public int ChildTopicsCount { get; set; }

        /// <summary>
        /// Số sub-topics đã hoàn thành
        /// </summary>
        /// <remarks>
        /// Đếm child topics có IsCompleted = true
        /// Dùng để tính CompletionPercentage
        /// </remarks>
        public int CompletedChildTopicsCount { get; set; }

        /// <summary>
        /// Phần trăm hoàn thành các sub-topics
        /// </summary>
        /// <remarks>
        /// = (CompletedChildTopicsCount / ChildTopicsCount) * 100
        /// VD: 3/5 = 60%
        /// Dùng để hiển thị progress bar cho sub-topics
        /// </remarks>
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Lần cuối student truy cập topic này
        /// </summary>
        /// <remarks>
        /// FUTURE FEATURE: Hiện tại = null
        /// Sẽ track khi student view topic content
        /// Dùng để identify "stale" topics hoặc recent activity
        /// </remarks>
        public DateTime? LastAccessedAt { get; set; }

        /// <summary>
        /// Số lần student đã xem topic này
        /// </summary>
        /// <remarks>
        /// FUTURE FEATURE: Hiện tại = 0
        /// Increment mỗi khi student click vào topic
        /// Dùng để identify "popular" topics hoặc topics cần review nhiều
        /// </remarks>
        public int ViewsCount { get; set; }

        /// <summary>
        /// Thời gian thực tế student đã dành cho topic này (phút)
        /// </summary>
        /// <remarks>
        /// FUTURE FEATURE: Hiện tại = 0
        /// Track time spent actively learning
        /// So sánh với EstimatedTimeMinutes để cải thiện estimates
        /// </remarks>
        public int TimeSpentMinutes { get; set; }
    }

    /*
     * USAGE EXAMPLES:
     * 
     * // 1. Hiển thị topic progress card
     * <div className="topic-progress-card">
     *   <h3>{stats.Title}</h3>
     *   
     *   // Overall status
     *   <div className="completion-badge">
     *     {stats.IsCompleted ? "✅ Hoàn thành" : "⏳ Đang học"}
     *   </div>
     *   
     *   // Sub-topics progress
     *   <div className="sub-progress">
     *     <span>Sub-topics: {stats.CompletedChildTopicsCount}/{stats.ChildTopicsCount}</span>
     *     <ProgressBar value={stats.CompletionPercentage} />
     *     <span>{stats.CompletionPercentage.toFixed(1)}%</span>
     *   </div>
     *   
     *   // Time tracking
     *   <div className="time-info">
     *     <span>⏱️ Dự kiến: {stats.EstimatedTimeMinutes} phút</span>
     *     {stats.TimeSpentMinutes > 0 && (
     *       <span>🕐 Đã học: {stats.TimeSpentMinutes} phút</span>
     *     )}
     *   </div>
     *   
     *   // Engagement metrics
     *   {stats.ViewsCount > 0 && (
     *     <span>👀 Đã xem: {stats.ViewsCount} lần</span>
     *   )}
     *   
     *   {stats.LastAccessedAt && (
     *     <span>📅 Lần cuối: {formatDate(stats.LastAccessedAt)}</span>
     *   )}
     * </div>
     * 
     * // 2. Generate learning insights
     * function analyzeTopicPerformance(stats) {
     *   const insights = [];
     *   
     *   // Progress insights
     *   if (stats.ChildTopicsCount > 0 && stats.CompletionPercentage < 50) {
     *     insights.push("🎯 Còn nhiều sub-topics chưa hoàn thành");
     *   }
     *   
     *   // Time insights
     *   if (stats.TimeSpentMinutes > stats.EstimatedTimeMinutes * 1.5) {
     *     insights.push("⏰ Mất nhiều thời gian hơn dự kiến");
     *   }
     *   
     *   // Engagement insights
     *   if (stats.ViewsCount > 5) {
     *     insights.push("🔄 Topic này cần review nhiều lần");
     *   }
     *   
     *   return insights;
     * }
     * 
     * // 3. API call example
     * const topicStats = await fetch(`/api/Topics/123/stats`);
     * // Returns TopicStatsDto with detailed metrics
     */
}