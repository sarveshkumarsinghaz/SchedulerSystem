using System.Threading.Tasks;
using SchedulerSystem.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using System;
using Azure.Storage.Queues;
using System.Text.Json;
using SchedulerSystem.Core.Models;

namespace SchedulerSystem.Infrastructure.Repositories
{
    public class QueueService : IQueueService
    {
        private readonly QueueClient _queueClient;

        public QueueService(IConfiguration configuration)
        {
            var connectionString = configuration["Azure:StorageQueueConnectionString"];
            var queueName = configuration["Azure:QueueName"];
            var options = new QueueClientOptions(QueueClientOptions.ServiceVersion.V2020_10_02);
            _queueClient = new QueueClient(connectionString, queueName, options);
            _queueClient.CreateIfNotExists();
        }

        public async Task EnqueueJobAsync(int scheduleId)
        {
            var message = new QueueMessageModel
            {
                ScheduleId = scheduleId,
                TriggeredAt = DateTime.UtcNow,
                Status = "Triggered"
            };
            var messageBody = JsonSerializer.Serialize(message);
            await _queueClient.SendMessageAsync(messageBody);
        }
    }
}
