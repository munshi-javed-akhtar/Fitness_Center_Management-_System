using System;

namespace FitnessCenter.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!; // SuperAdmin, Manager, Staff
        public bool IsActive { get; set; } = true;
    }
}
