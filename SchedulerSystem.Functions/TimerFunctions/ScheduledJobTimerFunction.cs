using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using SchedulerSystem.Infrastructure.Data;
using SchedulerSystem.Core.Entities;
using SchedulerSystem.Functions.Queue;

namespace SchedulerSystem.Functions.TimerFunctions
{
    public class ScheduledJobTimerFunction
    {
        private readonly SchedulerDbContext _dbContext;
        private readonly AzureQueueService _queueService;

        public ScheduledJobTimerFunction(SchedulerDbContext dbContext, AzureQueueService queueService)
        {
            _dbContext = dbContext;
            _queueService = queueService;
        }

        [FunctionName("ScheduledJobTimerFunction")]
        public async Task Run([TimerTrigger("0 0 * * *")] TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"ScheduledJobTimerFunction executed at: {DateTime.Now}");

            var schedules = await _dbContext.Schedules
                .Where(s => s.LastRun == null || s.LastRun < DateTime.Now.AddDays(-1)) // Example for daily jobs
                .ToListAsync();

            foreach (var schedule in schedules)
            {
                // Enqueue job to Azure Storage Queue
                var message = new QueueMessageModel
                {
                    ScheduleId = schedule.Id,
                    TriggeredAt = DateTime.UtcNow
                };

                await _queueService.EnqueueMessageAsync(message);

                // Update last run time
                schedule.LastRun = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}