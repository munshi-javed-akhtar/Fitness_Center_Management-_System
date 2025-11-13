using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IVisitService
    {
        Task<IEnumerable<Visit>> GetVisitsAsync(int customerId);
        Task RecordVisitAsync(int customerId);
    }
}
