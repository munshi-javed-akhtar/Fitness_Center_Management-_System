using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class VisitService : IVisitService
    {
        private readonly IUnitOfWork _uow;

        public VisitService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<Visit>> GetVisitsAsync(int customerId)
        {
            var repo = _uow.Repository<Visit>();
            var all = await repo.GetAllAsync();
            return all.Where(v => v.CustomerId == customerId);
        }

        public async Task RecordVisitAsync(int customerId)
        {
            var repo = _uow.Repository<Visit>();
            var visit = new Visit { CustomerId = customerId, VisitDate = System.DateTime.UtcNow };
            await repo.AddAsync(visit);
            await _uow.SaveChangesAsync();
        }
    }
}
