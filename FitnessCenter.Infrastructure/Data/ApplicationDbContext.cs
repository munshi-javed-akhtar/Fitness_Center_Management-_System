using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Infrastructure.Data
{
    // Use IdentityDbContext to integrate ASP.NET Core Identity (users/roles)
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<MembershipPlan> MembershipPlans { get; set; } = null!;
        public DbSet<Offer> Offers { get; set; } = null!;
        public DbSet<Membership> Memberships { get; set; } = null!;
        public DbSet<Visit> Visits { get; set; } = null!;
        public DbSet<Expense> Expenses { get; set; } = null!;
        public DbSet<Reminder> Reminders { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Sample plans
            modelBuilder.Entity<MembershipPlan>().HasData(
                new MembershipPlan { Id = 1, Name = "Monthly", DurationMonths = 1, Price = 50m, Description = "1 month plan" },
                new MembershipPlan { Id = 2, Name = "Quarterly", DurationMonths = 3, Price = 140m, Description = "3 months plan" },
                new MembershipPlan { Id = 3, Name = "Annual", DurationMonths = 12, Price = 500m, Description = "12 months plan" }
            );
        }
    }
}
