using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FitnessCenter.Application.Services;
using FitnessCenter.Application.Services.Implementations;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Tests.Services
{
    public class ReminderServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Reminder>> _mockRepo;
        private readonly ReminderService _service;

        public ReminderServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IRepository<Reminder>>();
            _mockUow.Setup(u => u.Repository<Reminder>()).Returns(_mockRepo.Object);
            _service = new ReminderService(_mockUow.Object);
        }

        [Fact]
        public async Task GetUpcomingAsync_ReturnsIncompleteReminders()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var reminders = new List<Reminder>
            {
                new Reminder { Id = 1, Message = "Future 1", Date = now.AddDays(1), IsCompleted = false },
                new Reminder { Id = 2, Message = "Future 2", Date = now.AddDays(2), IsCompleted = false },
                new Reminder { Id = 3, Message = "Past due", Date = now.AddDays(-1), IsCompleted = false },
                new Reminder { Id = 4, Message = "Completed", Date = now.AddDays(1), IsCompleted = true }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(reminders);

            // Act
            var result = await _service.GetUpcomingAsync();

            // Assert
            var resultList = result.ToList();
            // Only future non-completed reminders (2: Future1 and Future2)
            Assert.Equal(2, resultList.Count);
        }

        [Fact]
        public async Task MarkCompletedAsync_UpdatesReminder()
        {
            // Arrange
            var reminder = new Reminder { Id = 1, Message = "Test", IsCompleted = false };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(reminder);

            // Act
            await _service.MarkCompletedAsync(1);

            // Assert
            Assert.True(reminder.IsCompleted);
            _mockRepo.Verify(r => r.Update(It.IsAny<Reminder>()), Times.Once);
        }
    }
}
