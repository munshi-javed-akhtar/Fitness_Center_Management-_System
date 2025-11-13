using System;

namespace FitnessCenter.Core.Entities
{
    public class Reminder
    {
        public int Id { get; set; }
        public string Message { get; set; } = null!;
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
        
        /// <summary>
        /// Tracks when this reminder was processed by a background job.
        /// Used to prevent duplicate reminders from being created.
        /// </summary>
        public DateTime? ProcessedDate { get; set; }
        
        /// <summary>
        /// Relates reminder to a specific membership (for deduplication).
        /// </summary>
        public int? MembershipId { get; set; }
        
        /// <summary>
        /// Number of times this reminder has been processed (for retry tracking).
        /// </summary>
        public int ProcessAttempts { get; set; } = 0;
    }
}
