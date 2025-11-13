using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FitnessCenter.Application.Services;
using FitnessCenter.Application.Services.Implementations;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Tests.Services
{
    public class PlanServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<MembershipPlan>> _mockRepo;
        private readonly PlanService _service;

        public PlanServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IRepository<MembershipPlan>>();
            _mockUow.Setup(u => u.Repository<MembershipPlan>()).Returns(_mockRepo.Object);
            _service = new PlanService(_mockUow.Object);
        }

        [Fact]
        public async Task GetAllPlansAsync_ReturnsPlansList()
        {
            // Arrange
            var plans = new List<MembershipPlan>
            {
                new MembershipPlan { Id = 1, Name = "Monthly", DurationMonths = 1, Price = 50m },
                new MembershipPlan { Id = 2, Name = "Annual", DurationMonths = 12, Price = 500m }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(plans);

            // Act
            var result = await _service.GetAllPlansAsync();

            // Assert
            Assert.Equal(2, ((List<MembershipPlan>)result).Count);
        }

        [Fact]
        public async Task AddPlanAsync_AddsAndSaves()
        {
            // Arrange
            var plan = new MembershipPlan { Name = "Test", DurationMonths = 3, Price = 100m };

            // Act
            await _service.AddPlanAsync(plan);

            // Assert
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<MembershipPlan>()), Times.Once);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeletePlanAsync_ThrowsWhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((MembershipPlan)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeletePlanAsync(999));
        }
    }
}
