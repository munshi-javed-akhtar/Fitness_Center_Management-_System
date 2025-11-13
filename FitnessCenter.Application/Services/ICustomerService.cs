using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task MarkRenewalBlockedAsync(int customerId, bool blocked);
    }
}
