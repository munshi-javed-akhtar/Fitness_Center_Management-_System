using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Dtos;
using FitnessCenter.Core.Entities;

namespace FitnessCenter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "SuperAdmin,Manager")]
    public class RemindersController : ControllerBase
    {
        private readonly IReminderService _reminderService;

        public RemindersController(IReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        [HttpGet("upcoming")]
        public async Task<IEnumerable<ReminderDto>> GetUpcoming()
        {
            var list = await _reminderService.GetUpcomingAsync();
            return list.Select(r => new ReminderDto { Id = r.Id, Message = r.Message, Date = r.Date, IsCompleted = r.IsCompleted });
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CreateReminderDto dto)
        {
            var r = new Reminder { Message = dto.Message, Date = dto.Date, IsCompleted = false };
            await _reminderService.AddAsync(r);
            return CreatedAtAction(nameof(GetUpcoming), null);
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult> MarkCompleted(int id)
        {
            await _reminderService.MarkCompletedAsync(id);
            return NoContent();
        }
    }
}
