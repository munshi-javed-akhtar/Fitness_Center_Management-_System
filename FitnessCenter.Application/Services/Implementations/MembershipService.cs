using System;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _uow;

        public MembershipService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Membership> StartMembershipAsync(int customerId, int planId)
        {
            var planRepo = _uow.Repository<MembershipPlan>();
            var plan = await planRepo.GetByIdAsync(planId);
            if (plan == null) throw new InvalidOperationException("Plan not found");

            var membership = new Membership
            {
                CustomerId = customerId,
                PlanId = planId,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(plan.DurationMonths),
                Status = MembershipStatus.Active
            };

            var memRepo = _uow.Repository<Membership>();
            await memRepo.AddAsync(membership);
            await _uow.SaveChangesAsync();
            return membership;
        }

        public async Task FreezeMembershipAsync(int membershipId)
        {
            var memRepo = _uow.Repository<Membership>();
            var mem = await memRepo.GetByIdAsync(membershipId);
            if (mem == null) throw new InvalidOperationException("Membership not found");
            mem.Status = MembershipStatus.Frozen;
            memRepo.Update(mem);
            await _uow.SaveChangesAsync();
        }

        public async Task ExtendMembershipAsync(int membershipId, int additionalMonths)
        {
            var memRepo = _uow.Repository<Membership>();
            var mem = await memRepo.GetByIdAsync(membershipId);
            if (mem == null) throw new InvalidOperationException("Membership not found");
            mem.EndDate = mem.EndDate.AddMonths(additionalMonths);
            memRepo.Update(mem);
            await _uow.SaveChangesAsync();
        }
    }
}
