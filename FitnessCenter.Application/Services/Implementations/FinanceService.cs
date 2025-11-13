using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class FinanceService : IFinanceService
    {
        private readonly IUnitOfWork _uow;

        public FinanceService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<FinanceSummary>> GetMonthlySummaryAsync(int year)
        {
            var membershipRepo = _uow.Repository<Membership>();
            var planRepo = _uow.Repository<MembershipPlan>();
            var expenseRepo = _uow.Repository<Expense>();

            var memberships = (await membershipRepo.GetAllAsync()).ToList();
            var plans = (await planRepo.GetAllAsync()).ToDictionary(p => p.Id);
            var expenses = (await expenseRepo.GetAllAsync()).ToList();

            var result = new List<FinanceSummary>();

            for (int month = 1; month <= 12; month++)
            {
                decimal revenue = 0m;
                decimal expSum = 0m;

                // Revenue: sum of plan price for memberships that started in this month/year
                var mems = memberships.Where(m => m.StartDate.Year == year && m.StartDate.Month == month);
                foreach (var m in mems)
                {
                    if (plans.TryGetValue(m.PlanId, out var plan))
                    {
                        revenue += plan.Price;
                    }
                }

                // Expenses: sum expenses in month
                expSum = expenses.Where(e => e.Date.Year == year && e.Date.Month == month).Sum(e => e.Amount);

                result.Add(new FinanceSummary { Year = year, Month = month, Revenue = revenue, Expenses = expSum });
            }

            return result;
        }
    }
}
