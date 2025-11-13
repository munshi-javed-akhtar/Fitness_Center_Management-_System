using System;

namespace FitnessCenter.Core.Dtos
{
    public class CreateExpenseDto
    {
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
