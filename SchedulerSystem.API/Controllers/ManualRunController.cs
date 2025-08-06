using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SchedulerSystem.Core.DTOs;
using SchedulerSystem.Infrastructure.Repositories;
using SchedulerSystem.Core.Entities;

namespace SchedulerSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManualRunController : ControllerBase
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IQueueService _queueService;
        private readonly ScheduleRunLogRepository _scheduleRunLogRepository;

        public ManualRunController(IScheduleRepository scheduleRepository, IQueueService queueService, ScheduleRunLogRepository scheduleRunLogRepository)
        {
            _scheduleRepository = scheduleRepository;
            _queueService = queueService;
            _scheduleRunLogRepository = scheduleRunLogRepository;
        }

        [HttpPost("{scheduleId}")]
        public async Task<IActionResult> TriggerManualRun(int scheduleId)
        {
            var schedule = await _scheduleRepository.GetScheduleByIdAsync(scheduleId);
            if (schedule == null)
            {
                return NotFound();
            }

            // Enqueue the job to Azure Storage Queue
            await _queueService.EnqueueJobAsync(scheduleId);

            // Log the manual run in ScheduleRunLog
            var log = new ScheduleRunLog
            {
                ScheduleId = scheduleId,
                RunTime = System.DateTime.UtcNow,
                Status = "Triggered Manually"
            };
            await _scheduleRunLogRepository.CreateAsync(log);

            return Accepted(new { Message = "Job has been enqueued for manual run." });
        }
    }
}