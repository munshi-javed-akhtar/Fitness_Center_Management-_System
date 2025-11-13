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
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "SuperAdmin,Manager,Staff")]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpGet]
        public async Task<IEnumerable<ExpenseDto>> Get()
        {
            var expenses = await _expenseService.GetAllAsync();
            return expenses.Select(e => new ExpenseDto { Id = e.Id, Description = e.Description, Category = e.Category, Amount = e.Amount, Date = e.Date });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseDto>> Get(int id)
        {
            var e = await _expenseService.GetByIdAsync(id);
            if (e == null) return NotFound();
            return Ok(new ExpenseDto { Id = e.Id, Description = e.Description, Category = e.Category, Amount = e.Amount, Date = e.Date });
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CreateExpenseDto dto)
        {
            var expense = new Expense { Description = dto.Description, Category = dto.Category, Amount = dto.Amount, Date = dto.Date };
            await _expenseService.AddAsync(expense);
            return CreatedAtAction(nameof(Get), new { id = expense.Id }, null);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _expenseService.DeleteAsync(id);
            return NoContent();
        }
    }
}
