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
    public class CustomerServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Customer>> _mockRepo;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockRepo = new Mock<IRepository<Customer>>();
            _mockUow.Setup(u => u.Repository<Customer>()).Returns(_mockRepo.Object);
            _service = new CustomerService(_mockUow.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllCustomers()
        {
            // Arrange
            var customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "John", Email = "john@example.com", Contact = "123", Address = "Main St" },
                new Customer { Id = 2, Name = "Jane", Email = "jane@example.com", Contact = "456", Address = "Oak St" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(customers);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, ((List<Customer>)result).Count);
            _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task AddAsync_CallsRepositoryAdd()
        {
            // Arrange
            var customer = new Customer { Name = "Test", Email = "test@ex.com", Contact = "999", Address = "Test St" };

            // Act
            await _service.AddAsync(customer);

            // Assert
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task MarkRenewalBlockedAsync_UpdatesCustomer()
        {
            // Arrange
            var customer = new Customer { Id = 1, Name = "Test", IsBannedForRenewal = false };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

            // Act
            await _service.MarkRenewalBlockedAsync(1, true);

            // Assert
            Assert.True(customer.IsBannedForRenewal);
            _mockRepo.Verify(r => r.Update(It.IsAny<Customer>()), Times.Once);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
