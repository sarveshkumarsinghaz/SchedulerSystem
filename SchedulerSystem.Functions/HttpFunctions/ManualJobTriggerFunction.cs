using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SchedulerSystem.Functions.Queue;

namespace SchedulerSystem.Functions.HttpFunctions
{
    public class ManualJobTriggerFunction
    {
        private readonly AzureQueueService _queueService;

        public ManualJobTriggerFunction(AzureQueueService queueService)
        {
            _queueService = queueService;
        }

        [FunctionName("ManualJobTrigger")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "manualjobtrigger")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Manual job trigger function processed a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var data = JsonConvert.DeserializeObject<ManualJobTriggerRequest>(requestBody);

            if (data == null || data.ScheduleId <= 0)
            {
                return new BadRequestObjectResult("Invalid request data.");
            }

            // Enqueue job message
            await _queueService.EnqueueJobAsync(data.ScheduleId);

            return new OkObjectResult($"Job for Schedule ID {data.ScheduleId} has been enqueued.");
        }
    }

    public class ManualJobTriggerRequest
    {
        public int ScheduleId { get; set; }
    }
}