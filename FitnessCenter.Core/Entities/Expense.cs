using System;

namespace FitnessCenter.Core.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
