using System;

namespace FitnessCenter.Core.Dtos
{
    public class ReminderDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = null!;
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
    }
}
