using System;

namespace FitnessCenter.Core.Entities
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int DurationMonths { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
