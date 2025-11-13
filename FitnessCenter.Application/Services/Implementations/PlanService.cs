using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _uow;

        public PlanService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddPlanAsync(MembershipPlan plan)
        {
            var repo = _uow.Repository<MembershipPlan>();
            await repo.AddAsync(plan);
            await _uow.SaveChangesAsync();
        }

        public async Task DeletePlanAsync(int id)
        {
            var repo = _uow.Repository<MembershipPlan>();
            var plan = await repo.GetByIdAsync(id);
            if (plan == null) throw new InvalidOperationException("Plan not found");
            repo.Delete(plan);
            await _uow.SaveChangesAsync();
        }

        public async Task<IEnumerable<MembershipPlan>> GetAllPlansAsync()
        {
            var repo = _uow.Repository<MembershipPlan>();
            return await repo.GetAllAsync();
        }

        public async Task<MembershipPlan?> GetByIdAsync(int id)
        {
            var repo = _uow.Repository<MembershipPlan>();
            return await repo.GetByIdAsync(id);
        }

        public async Task UpdatePlanAsync(MembershipPlan plan)
        {
            var repo = _uow.Repository<MembershipPlan>();
            repo.Update(plan);
            await _uow.SaveChangesAsync();
        }
    }
}
