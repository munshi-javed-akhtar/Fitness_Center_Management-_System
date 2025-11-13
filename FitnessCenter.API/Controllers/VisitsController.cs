using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Dtos;

namespace FitnessCenter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "SuperAdmin,Manager,Staff")]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitService _visitService;

        public VisitsController(IVisitService visitService)
        {
            _visitService = visitService;
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IEnumerable<VisitDto>> GetByCustomer(int customerId)
        {
            var visits = await _visitService.GetVisitsAsync(customerId);
            return visits.Select(v => new VisitDto { Id = v.Id, CustomerId = v.CustomerId, VisitDate = v.VisitDate });
        }

        [HttpPost("customer/{customerId}/record")]
        public async Task<ActionResult> Record(int customerId)
        {
            await _visitService.RecordVisitAsync(customerId);
            return NoContent();
        }
    }
}
