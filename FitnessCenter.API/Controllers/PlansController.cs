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
    public class PlansController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IEnumerable<PlanDto>> Get()
        {
            var plans = await _planService.GetAllPlansAsync();
            return plans.Select(p => new PlanDto { Id = p.Id, Name = p.Name, DurationMonths = p.DurationMonths, Price = p.Price, Description = p.Description });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PlanDto>> Get(int id)
        {
            var p = await _planService.GetByIdAsync(id);
            if (p == null) return NotFound();
            return Ok(new PlanDto { Id = p.Id, Name = p.Name, DurationMonths = p.DurationMonths, Price = p.Price, Description = p.Description });
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] PlanDto dto)
        {
            var plan = new MembershipPlan { Name = dto.Name, DurationMonths = dto.DurationMonths, Price = dto.Price, Description = dto.Description };
            await _planService.AddPlanAsync(plan);
            return CreatedAtAction(nameof(Get), new { id = plan.Id }, null);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] PlanDto dto)
        {
            if (id != dto.Id) return BadRequest("Mismatched id");
            var existing = await _planService.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = dto.Name;
            existing.DurationMonths = dto.DurationMonths;
            existing.Price = dto.Price;
            existing.Description = dto.Description;
            await _planService.UpdatePlanAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _planService.DeletePlanAsync(id);
            return NoContent();
        }
    }
}
