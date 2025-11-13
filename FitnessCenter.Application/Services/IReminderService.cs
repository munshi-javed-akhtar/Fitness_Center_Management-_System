using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Application.Services
{
    public interface IReminderService
    {
        Task<IEnumerable<Reminder>> GetUpcomingAsync();
        Task AddAsync(Reminder reminder);
        Task MarkCompletedAsync(int reminderId);
    }
}
