# FitnessCenter.Application

Business logic layer: service implementations, validators, and orchestration.

## Services

Each service implements a corresponding interface and uses `IUnitOfWork` to access repositories.

### CustomerService
- `GetAllAsync()` — Retrieve all customers
- `GetByIdAsync(id)` — Get a customer by ID
- `AddAsync(customer)` — Create a new customer
- `UpdateAsync(customer)` — Update customer details
- `MarkRenewalBlockedAsync(customerId, blocked)` — Block/unblock renewal

### PlanService
- `GetAllPlansAsync()` — List all membership plans
- `GetByIdAsync(id)` — Get a plan
- `AddPlanAsync(plan)` — Create a new plan
- `UpdatePlanAsync(plan)` — Update a plan
- `DeletePlanAsync(id)` — Delete a plan

### MembershipService
- `StartMembershipAsync(customerId, planId)` — Create a membership for a customer
- `FreezeMembershipAsync(membershipId)` — Pause an active membership
- `ExtendMembershipAsync(membershipId, months)` — Extend end date

### VisitService
- `GetVisitsAsync(customerId)` — Get all visits for a customer
- `RecordVisitAsync(customerId)` — Log a gym visit

### ExpenseService
- `GetAllAsync()` — List all expenses
- `GetByIdAsync(id)` — Get an expense
- `AddAsync(expense)` — Record an expense
- `UpdateAsync(expense)` — Update an expense
- `DeleteAsync(id)` — Delete an expense

### ReminderService
- `GetUpcomingAsync()` — Get incomplete reminders with future dates
- `AddAsync(reminder)` — Create a reminder
- `MarkCompletedAsync(reminderId)` — Mark a reminder done

### FinanceService
- `GetMonthlySummaryAsync(year)` — Get revenue, expenses, profit for each month of a year
  - Revenue = sum(membership prices) for memberships started that month
  - Expenses = sum(expense amounts) for that month
  - Profit = Revenue - Expenses

## Validators

FluentValidation rules for DTOs to ensure data quality:

- **`CreateCustomerDtoValidator`** — Validates customer name, email, contact, address, DOB
- **`UpdateCustomerDtoValidator`** — Same as above, plus ID validation
- **`CreateExpenseDtoValidator`** — Validates description, category, amount > 0, date not in future
- **`CreateReminderDtoValidator`** — Validates message length, date must be in future

Validators are auto-registered in `Program.cs` and automatically invoked by ASP.NET Core when DTOs are posted to controllers.

## Extension Points

To add a new service:

1. Create an interface in `Services/I<ServiceName>.cs`
2. Implement it in `Services/Implementations/<ServiceName>.cs`
3. Inject `IUnitOfWork` in the constructor
4. Register in `Program.cs`: `services.AddScoped<IMyService, MyService>();`
5. Add validators if needed in `Validators/`

Example:
```csharp
public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    public async Task SendAsync(string to, string subject, string body)
    {
        // Implementation
    }
}

// In Program.cs
services.AddScoped<IEmailService, EmailService>();
```

## Testing

Services are tested with unit tests in `FitnessCenter.Tests/Services/`:
- Mock `IUnitOfWork` and repositories
- Assert behavior and repository method calls
- Use Moq for mock setup

Example:
```csharp
public class CustomerServiceTests
{
    [Fact]
    public async Task AddAsync_CallsRepositoryAdd()
    {
        var customer = new Customer { /* ... */ };
        await _service.AddAsync(customer);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
    }
}
```