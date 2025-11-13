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
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IEnumerable<CustomerDto>> Get()
        {
            var customers = await _customerService.GetAllAsync();
            return customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                DateOfBirth = c.DateOfBirth,
                Contact = c.Contact,
                Address = c.Address,
                Email = c.Email,
                IsBannedForRenewal = c.IsBannedForRenewal
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> Get(int id)
        {
            var c = await _customerService.GetByIdAsync(id);
            if (c == null) return NotFound();
            return Ok(new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                DateOfBirth = c.DateOfBirth,
                Contact = c.Contact,
                Address = c.Address,
                Email = c.Email,
                IsBannedForRenewal = c.IsBannedForRenewal
            });
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
                Contact = dto.Contact,
                Address = dto.Address,
                Email = dto.Email
            };
            await _customerService.AddAsync(customer);
            return CreatedAtAction(nameof(Get), new { id = customer.Id }, null);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UpdateCustomerDto dto)
        {
            if (id != dto.Id) return BadRequest("Mismatched id");
            var existing = await _customerService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            existing.DateOfBirth = dto.DateOfBirth;
            existing.Contact = dto.Contact;
            existing.Address = dto.Address;
            existing.Email = dto.Email;

            await _customerService.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var c = await _customerService.GetByIdAsync(id);
            if (c == null) return NotFound();
            // Use repository or service to delete; for now mark banned or remove via repo
            // Implement Delete in service if desired
            return StatusCode(501);
        }

        [HttpPost("{id}/blockRenewal")]
        public async Task<ActionResult> BlockRenewal(int id, [FromQuery] bool block = true)
        {
            await _customerService.MarkRenewalBlockedAsync(id, block);
            return NoContent();
        }
    }
}
