using Microsoft.AspNetCore.Mvc;
using SchedulerSystem.Core.DTOs;
using SchedulerSystem.Infrastructure.Repositories;
using SchedulerSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace SchedulerSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchedulesController : ControllerBase
    {
        private readonly IScheduleRepository _scheduleRepository;

        public SchedulesController(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetSchedules()
        {
            var schedules = await _scheduleRepository.GetAllSchedulesAsync();
            var resultDtos = schedules.Select(s => new ScheduleDto
            {
                Id = s.Id,
                FormId = s.FormId,
                Frequency = s.Frequency.ToString(),
                PeriodicFrequency = s.PeriodicFrequency?.ToString(),
                LastRun = s.LastRun
            });
            return Ok(resultDtos);
        }

        [HttpPost]
        public async Task<ActionResult<ScheduleDto>> CreateSchedule(ScheduleDto scheduleDto)
        {
            // Map DTO to entity
            var schedule = new SchedulerSystem.Core.Entities.Schedule
            {
                FormId = scheduleDto.FormId,
                Frequency = Enum.TryParse<FrequencyType>(scheduleDto.Frequency, out var freq) ? freq : FrequencyType.Daily,
                PeriodicFrequency = (scheduleDto.PeriodicFrequency != null && Enum.TryParse<PeriodicFrequencyType>(scheduleDto.PeriodicFrequency, out var pfreq)) ? pfreq : (PeriodicFrequencyType?)null,
                LastRun = scheduleDto.LastRun
            };
            var createdSchedule = await _scheduleRepository.CreateScheduleAsync(schedule);

            // Map entity to DTO
            var resultDto = new ScheduleDto
            {
                Id = createdSchedule.Id,
                FormId = createdSchedule.FormId,
                Frequency = createdSchedule.Frequency.ToString(),
                PeriodicFrequency = createdSchedule.PeriodicFrequency?.ToString(),
                LastRun = createdSchedule.LastRun
            };
            return CreatedAtAction(nameof(GetSchedules), new { id = resultDto.Id }, resultDto);
        }
    }
}