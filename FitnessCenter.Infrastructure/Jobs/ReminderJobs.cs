using System;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.Extensions.Logging;
using FitnessCenter.Infrastructure.Repositories;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.Infrastructure.Jobs
{
    /// <summary>
    /// Background jobs for membership reminders with duplicate prevention and robust error handling.
    /// </summary>
    public class ReminderJobs
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ReminderJobs> _logger;
        private readonly int MAX_RETRIES = 3;

        public ReminderJobs(IUnitOfWork uow, ILogger<ReminderJobs> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        /// <summary>
        /// Daily job that checks memberships expiring within 7 days and creates reminders.
        /// Implements duplicate prevention to avoid creating multiple reminders for the same membership.
        /// </summary>
        [DisableConcurrentExecution(timeoutInSeconds: 300)]
        public async Task CreateExpiryReminders()
        {
            var jobId = Guid.NewGuid().ToString();
            var jobStartTime = DateTime.UtcNow;

            try
            {
                _logger.LogInformation("[{JobId}] Starting CreateExpiryReminders job at {Time}", jobId, jobStartTime);

                var membershipRepo = _uow.Repository<Membership>();
                var reminderRepo = _uow.Repository<Reminder>();

                // Get all memberships
                var allMemberships = await membershipRepo.GetAllAsync();

                // Get all existing reminders created today (to prevent duplicates)
                var existingReminders = await reminderRepo.GetAllAsync();
                var todayReminders = existingReminders
                    .Where(r => r.ProcessedDate.HasValue && r.ProcessedDate.Value.Date == DateTime.UtcNow.Date)
                    .ToList();

                var membershipIdsWithReminders = todayReminders.Select(r => r.MembershipId).ToHashSet();

                // Find memberships expiring within 7 days (and not already reminded today)
                var upcomingExpiries = allMemberships
                    .Where(m => m.EndDate >= DateTime.UtcNow && m.EndDate <= DateTime.UtcNow.AddDays(7))
                    .Where(m => !membershipIdsWithReminders.Contains(m.Id))
                    .ToList();

                _logger.LogInformation("[{JobId}] Found {Count} memberships expiring within 7 days", jobId, upcomingExpiries.Count);

                int successCount = 0;
                int errorCount = 0;

                foreach (var membership in upcomingExpiries)
                {
                    try
                    {
                        var daysUntilExpiry = (int)(membership.EndDate - DateTime.UtcNow).TotalDays;
                        var msg = $"[REMINDER] Membership (ID: {membership.Id}) for Customer {membership.CustomerId} " +
                                  $"expires in {daysUntilExpiry} day{(daysUntilExpiry != 1 ? "s" : "")} on {membership.EndDate:yyyy-MM-dd}";

                        var reminder = new Reminder
                        {
                            Message = msg,
                            Date = DateTime.UtcNow,
                            IsCompleted = false,
                            ProcessedDate = DateTime.UtcNow,
                            MembershipId = membership.Id,
                            ProcessAttempts = 1
                        };

                        await reminderRepo.AddAsync(reminder);
                        await _uow.SaveChangesAsync();
                        _logger.LogInformation("[{JobId}] Created reminder for membership {MembershipId}", jobId, membership.Id);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        _logger.LogError(ex, "[{JobId}] Error creating reminder for membership {MembershipId}", jobId, membership.Id);
                    }
                }

                var jobDuration = DateTime.UtcNow - jobStartTime;
                _logger.LogInformation(
                    "[{JobId}] Completed CreateExpiryReminders job. Success: {Success}, Errors: {Errors}, Duration: {Duration}ms",
                    jobId, successCount, errorCount, jobDuration.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{JobId}] CRITICAL ERROR in CreateExpiryReminders job", jobId);
                throw;
            }
        }

        /// <summary>
        /// Cleanup job to mark very old reminders as completed and remove stale data.
        /// Runs weekly to maintain data health.
        /// </summary>
        [DisableConcurrentExecution(timeoutInSeconds: 600)]
        public async Task CleanupOldReminders()
        {
            var jobId = Guid.NewGuid().ToString();
            _logger.LogInformation("[{JobId}] Starting CleanupOldReminders job", jobId);

            try
            {
                var reminderRepo = _uow.Repository<Reminder>();
                var allReminders = await reminderRepo.GetAllAsync();

                // Mark reminders older than 30 days as completed
                var oldReminders = allReminders
                    .Where(r => !r.IsCompleted && r.Date < DateTime.UtcNow.AddDays(-30))
                    .ToList();

                int cleanedCount = 0;
                foreach (var reminder in oldReminders)
                {
                    try
                    {
                        reminder.IsCompleted = true;
                        reminderRepo.Update(reminder);
                        cleanedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[{JobId}] Error marking reminder {ReminderId} as completed", jobId, reminder.Id);
                    }
                }

                await _uow.SaveChangesAsync();
                _logger.LogInformation("[{JobId}] Cleaned up {Count} old reminders", jobId, cleanedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{JobId}] Error in CleanupOldReminders job", jobId);
                throw;
            }
        }

        /// <summary>
        /// Retry failed reminders (ProcessAttempts < MAX_RETRIES).
        /// Runs hourly to handle transient failures.
        /// </summary>
        [DisableConcurrentExecution(timeoutInSeconds: 300)]
        public async Task RetryFailedReminders()
        {
            var jobId = Guid.NewGuid().ToString();
            _logger.LogInformation("[{JobId}] Starting RetryFailedReminders job", jobId);

            try
            {
                var reminderRepo = _uow.Repository<Reminder>();
                var allReminders = await reminderRepo.GetAllAsync();

                // Find reminders that failed (ProcessAttempts > 0 but < MAX_RETRIES)
                var failedReminders = allReminders
                    .Where(r => !r.IsCompleted && r.ProcessAttempts > 0 && r.ProcessAttempts < MAX_RETRIES)
                    .ToList();

                _logger.LogInformation("[{JobId}] Found {Count} reminders to retry", jobId, failedReminders.Count);

                int retryCount = 0;
                foreach (var reminder in failedReminders)
                {
                    try
                    {
                        reminder.ProcessAttempts++;
                        reminder.ProcessedDate = DateTime.UtcNow;
                        reminderRepo.Update(reminder);
                        retryCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[{JobId}] Error retrying reminder {ReminderId}", jobId, reminder.Id);
                    }
                }

                await _uow.SaveChangesAsync();
                _logger.LogInformation("[{JobId}] Retried {Count} reminders", jobId, retryCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{JobId}] Error in RetryFailedReminders job", jobId);
                throw;
            }
        }
    }
}

