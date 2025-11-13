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
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpPost("start")]
        public async Task<ActionResult<MembershipDto>> Start([FromQuery] int customerId, [FromQuery] int planId)
        {
            var membership = await _membershipService.StartMembershipAsync(customerId, planId);
            var dto = new MembershipDto { Id = membership.Id, CustomerId = membership.CustomerId, PlanId = membership.PlanId, StartDate = membership.StartDate, EndDate = membership.EndDate, Status = membership.Status.ToString() };
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MembershipDto>> Get(int id)
        {
            // For now, use repository via service if added; skipping detailed retrieval for skeleton
            return NotFound();
        }

        [HttpPost("{id}/freeze")]
        public async Task<ActionResult> Freeze(int id)
        {
            await _membershipService.FreezeMembershipAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/extend")]
        public async Task<ActionResult> Extend(int id, [FromQuery] int months)
        {
            await _membershipService.ExtendMembershipAsync(id, months);
            return NoContent();
        }
    }
}
