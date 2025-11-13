using System;

namespace FitnessCenter.Core.Dtos
{
    public class VisitDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime VisitDate { get; set; }
    }
}
