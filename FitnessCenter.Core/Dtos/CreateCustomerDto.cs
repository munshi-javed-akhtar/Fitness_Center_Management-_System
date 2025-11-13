using System;

namespace FitnessCenter.Core.Dtos
{
    public class CreateCustomerDto
    {
        public string Name { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Contact { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
