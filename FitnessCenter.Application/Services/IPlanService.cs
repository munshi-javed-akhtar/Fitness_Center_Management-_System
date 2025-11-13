using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IPlanService
    {
        Task<IEnumerable<MembershipPlan>> GetAllPlansAsync();
        Task<MembershipPlan?> GetByIdAsync(int id);
        Task AddPlanAsync(MembershipPlan plan);
        Task UpdatePlanAsync(MembershipPlan plan);
        Task DeletePlanAsync(int id);
    }
}
