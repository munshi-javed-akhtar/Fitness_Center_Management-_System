using System;

namespace FitnessCenter.Core.Dtos
{
    public class PlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int DurationMonths { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
