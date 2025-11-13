using System;

namespace FitnessCenter.Core.Entities
{
    public class FinanceSummary
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit => Revenue - Expenses;
    }
}
