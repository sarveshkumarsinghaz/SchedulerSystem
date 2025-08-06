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
    public class FormsController : ControllerBase
    {
        private readonly IFormRepository _formRepository;

        public FormsController(IFormRepository formRepository)
        {
            _formRepository = formRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateForm([FromBody] FormDto formDto)
        {
            if (formDto == null)
            {
                return BadRequest("Form data is required.");
            }

            // Map DTO to entity
            var form = new SchedulerSystem.Core.Entities.Form
            {
                Name = formDto.Name,
                Frequency = Enum.TryParse<FrequencyType>(formDto.Frequency, out var freq) ? freq : FrequencyType.Daily,
                PeriodicFrequency = (formDto.PeriodicFrequency != null && Enum.TryParse<PeriodicFrequencyType>(formDto.PeriodicFrequency, out var pfreq)) ? pfreq : (PeriodicFrequencyType?)null
            };
            var createdForm = await _formRepository.CreateFormAsync(form);

            // Map entity to DTO
            var resultDto = new FormDto
            {
                Id = createdForm.Id,
                Name = createdForm.Name,
                Frequency = createdForm.Frequency.ToString(),
                PeriodicFrequency = createdForm.PeriodicFrequency?.ToString()
            };
            return CreatedAtAction(nameof(GetForm), new { id = resultDto.Id }, resultDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetForm(int id)
        {
            var form = await _formRepository.GetFormByIdAsync(id);
            if (form == null)
            {
                return NotFound();
            }
            var resultDto = new FormDto
            {
                Id = form.Id,
                Name = form.Name,
                Frequency = form.Frequency.ToString(),
                PeriodicFrequency = form.PeriodicFrequency?.ToString()
            };
            return Ok(resultDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FormDto>>> GetForms()
        {
            var forms = await _formRepository.GetAllFormsAsync();
            var resultDtos = forms.Select(f => new FormDto
            {
                Id = f.Id,
                Name = f.Name,
                Frequency = f.Frequency.ToString(),
                PeriodicFrequency = f.PeriodicFrequency?.ToString()
            });
            return Ok(resultDtos);
        }
    }
}