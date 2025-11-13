using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class ExpenseService : IExpenseService
    {
        private readonly IUnitOfWork _uow;

        public ExpenseService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddAsync(Expense expense)
        {
            var repo = _uow.Repository<Expense>();
            await repo.AddAsync(expense);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var repo = _uow.Repository<Expense>();
            var e = await repo.GetByIdAsync(id);
            if (e == null) throw new InvalidOperationException("Expense not found");
            repo.Delete(e);
            await _uow.SaveChangesAsync();
        }

        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            var repo = _uow.Repository<Expense>();
            return await repo.GetAllAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            var repo = _uow.Repository<Expense>();
            return await repo.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Expense expense)
        {
            var repo = _uow.Repository<Expense>();
            repo.Update(expense);
            await _uow.SaveChangesAsync();
        }
    }
}
