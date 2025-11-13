using System;

namespace FitnessCenter.Core.Entities
{
    public class Visit
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime VisitDate { get; set; }
    }
}
