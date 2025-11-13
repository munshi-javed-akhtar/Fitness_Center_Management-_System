using System;

namespace FitnessCenter.Core.Entities
{
    public class Offer
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public decimal DiscountPercentage { get; set; }
        public DateTime ValidTill { get; set; }
        public int PlanId { get; set; }
    }
}
