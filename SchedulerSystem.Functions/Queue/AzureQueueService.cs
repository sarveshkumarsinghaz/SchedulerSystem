using System;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;

namespace SchedulerSystem.Functions.Queue
{
    public class AzureQueueService
    {
        private readonly QueueClient _queueClient;

        public AzureQueueService(string connectionString, string queueName)
        {
            _queueClient = new QueueClient(connectionString, queueName);
            _queueClient.CreateIfNotExists();
        }

        public async Task EnqueueMessageAsync<T>(T message)
        {
            var messageBody = JsonSerializer.Serialize(message);
            await _queueClient.SendMessageAsync(messageBody);
        }

        public async Task<QueueMessage[]> PeekMessagesAsync(int maxMessages)
        {
            PeekedMessage[] peekedMessages = await _queueClient.PeekMessagesAsync(maxMessages);
            return Array.ConvertAll(peekedMessages, msg => new QueueMessage { MessageId = msg.MessageId, Body = msg.MessageText });
        }

        public async Task EnqueueJobAsync(int scheduleId)
        {
            var message = new SchedulerSystem.Core.Models.QueueMessageModel
            {
                ScheduleId = scheduleId,
                TriggeredAt = DateTime.UtcNow,
                Status = "Triggered"
            };
            await EnqueueMessageAsync(message);
        }
    }

    public class QueueMessage
    {
        public string MessageId { get; set; }
        public string Body { get; set; }
    }
}