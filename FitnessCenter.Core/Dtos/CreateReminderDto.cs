using System;

namespace FitnessCenter.Core.Dtos
{
    public class CreateReminderDto
    {
        public string Message { get; set; } = null!;
        public DateTime Date { get; set; }
    }
}
