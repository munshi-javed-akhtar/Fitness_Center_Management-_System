using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services.Implementations
{
    public class ReminderService : IReminderService
    {
        private readonly IUnitOfWork _uow;

        public ReminderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddAsync(Reminder reminder)
        {
            var repo = _uow.Repository<Reminder>();
            await repo.AddAsync(reminder);
            await _uow.SaveChangesAsync();
        }

        public async Task<IEnumerable<Reminder>> GetUpcomingAsync()
        {
            var repo = _uow.Repository<Reminder>();
            var all = await repo.GetAllAsync();
            var now = DateTime.UtcNow;
            return all.Where(r => !r.IsCompleted && r.Date >= now).OrderBy(r => r.Date);
        }

        public async Task MarkCompletedAsync(int reminderId)
        {
            var repo = _uow.Repository<Reminder>();
            var r = await repo.GetByIdAsync(reminderId);
            if (r == null) throw new InvalidOperationException("Reminder not found");
            r.IsCompleted = true;
            repo.Update(r);
            await _uow.SaveChangesAsync();
        }
    }
}
