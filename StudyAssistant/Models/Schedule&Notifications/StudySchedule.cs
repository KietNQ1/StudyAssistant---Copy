using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Models
{
    public class StudySchedule
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        public int? CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public int? TopicId { get; set; }
        [ForeignKey("TopicId")]
        public Topic? Topic { get; set; }

        public int? QuizId { get; set; }
        [ForeignKey("QuizId")]
        public Quiz? Quiz { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public DateTime ScheduledDate { get; set; }

        public TimeSpan? ScheduledTime { get; set; }

        public int? DurationMinutes { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "pending"; // pending/in_progress/completed/missed/cancelled

        public DateTime? CompletedAt { get; set; }

        public bool IsRecurring { get; set; } = false;

        [MaxLength(50)]
        public string? RecurrenceType { get; set; } // none/daily/weekly/monthly

        [Required]
        [MaxLength(50)]
        public string Priority { get; set; } = "medium"; // low/medium/high/urgent

        public bool EnableReminder { get; set; } = false;

        public int? ReminderMinutesBefore { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<ScheduleReminder> ScheduleReminders { get; set; } = new List<ScheduleReminder>();
    }
}
