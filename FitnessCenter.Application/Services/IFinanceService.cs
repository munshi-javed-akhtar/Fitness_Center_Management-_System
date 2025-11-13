using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IFinanceService
    {
        Task<IEnumerable<FinanceSummary>> GetMonthlySummaryAsync(int year);
    }
}
