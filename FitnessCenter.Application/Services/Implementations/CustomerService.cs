using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _uow;

        public CustomerService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddAsync(Customer customer)
        {
            var repo = _uow.Repository<Customer>();
            await repo.AddAsync(customer);
            await _uow.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            var repo = _uow.Repository<Customer>();
            return await repo.GetAllAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            var repo = _uow.Repository<Customer>();
            return await repo.GetByIdAsync(id);
        }

        public async Task MarkRenewalBlockedAsync(int customerId, bool blocked)
        {
            var repo = _uow.Repository<Customer>();
            var customer = await repo.GetByIdAsync(customerId);
            if (customer == null) throw new InvalidOperationException("Customer not found");
            customer.IsBannedForRenewal = blocked;
            repo.Update(customer);
            await _uow.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var repo = _uow.Repository<Customer>();
            repo.Update(customer);
            await _uow.SaveChangesAsync();
        }
    }
}
