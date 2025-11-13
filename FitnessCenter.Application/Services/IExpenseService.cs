using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IExpenseService
    {
        Task<IEnumerable<Expense>> GetAllAsync();
        Task<Expense?> GetByIdAsync(int id);
        Task AddAsync(Expense expense);
        Task UpdateAsync(Expense expense);
        Task DeleteAsync(int id);
    }
}
