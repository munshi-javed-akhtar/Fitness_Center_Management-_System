using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IMembershipService
    {
        Task<Membership> StartMembershipAsync(int customerId, int planId);
        Task FreezeMembershipAsync(int membershipId);
        Task ExtendMembershipAsync(int membershipId, int additionalMonths);
    }
}
