using System;

namespace FitnessCenter.Core.Entities
{
    public enum MembershipStatus
    {
        Active,
        Frozen,
        Expired
    }

    public class Membership
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public MembershipStatus Status { get; set; }
    }
}
