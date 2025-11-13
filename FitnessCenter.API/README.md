# FitnessCenter.API

ASP.NET Core 8.0 Web API providing RESTful endpoints for the Fitness Center Management System.

## Controllers

Each controller handles a domain resource and uses dependency injection for services.

### TokenController (Unauthenticated)
- `POST /api/token/login` — Authenticate and receive JWT token
  - **Request:** `{ "username": "superadmin", "password": "SuperAdmin123!" }`
  - **Response:** `{ "token": "...", "expires": "..." }`

### CustomersController (Manager+)
- `GET /api/customers` — List all customers
- `GET /api/customers/{id}` — Get by ID
- `POST /api/customers` — Create (requires DTO validation)
- `PUT /api/customers/{id}` — Update
- `POST /api/customers/{id}/blockRenewal?block=true` — Toggle renewal block

### PlansController (Manager+)
- `GET /api/plans` — List all plans
- `GET /api/plans/{id}` — Get by ID
- `POST /api/plans` — Create
- `PUT /api/plans/{id}` — Update
- `DELETE /api/plans/{id}` — Delete

### MembershipsController (Manager+)
- `POST /api/memberships/start?customerId=1&planId=2` — Start membership
- `POST /api/memberships/{id}/freeze` — Freeze
- `POST /api/memberships/{id}/extend?months=3` — Extend duration

### VisitsController (Staff+)
- `GET /api/visits/customer/{customerId}` — Get visits
- `POST /api/visits/customer/{customerId}/record` — Record a visit

### ExpensesController (Staff+)
- `GET /api/expenses` — List all
- `GET /api/expenses/{id}` — Get by ID
- `POST /api/expenses` — Create
- `DELETE /api/expenses/{id}` — Delete

### RemindersController (Manager+)
- `GET /api/reminders/upcoming` — Get upcoming incomplete reminders
- `POST /api/reminders` — Create reminder
- `POST /api/reminders/{id}/complete` — Mark completed

### FinanceController (Manager+)
- `GET /api/finance/monthly/{year}` — Get monthly summaries for a year
  - Returns array of { Year, Month, Revenue, Expenses, Profit }

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""  // Set to SQL Server connection string
  },
  "AdminUser": {
    "Email": "superadmin@local",
    "UserName": "superadmin",
    "Password": "SuperAdmin123!"
  },
  "Jwt": {
    "Key": "ReplaceThisWithASecureKeyForProductionChangeNow",
    "Issuer": "FitnessCenter",
    "Audience": "FitnessCenterClients",
    "ExpireMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

### Authentication

- JWT Bearer tokens required for all endpoints except `/api/token/login`
- Roles: SuperAdmin, Manager, Staff
- `[Authorize(Roles = "...")]` attribute enforces access control on controllers

### Startup

`Program.cs` handles:
- DbContext registration (SQL Server or InMemory)
- Identity setup with password policy
- Repository/UnitOfWork DI
- Service registration
- JWT authentication middleware
- FluentValidation auto-validation
- Hangfire job scheduling
- Roles and SuperAdmin seeding

## Middleware & Middleware Order

1. HTTPS Redirect
2. Authentication
3. Authorization
4. Hangfire Dashboard

## Error Handling

Controllers return:
- `200 OK` — Success
- `201 Created` — Resource created
- `204 No Content` — Success with no body
- `400 Bad Request` — Validation failed (FluentValidation)
- `401 Unauthorized` — Missing/invalid token
- `403 Forbidden` — Insufficient role
- `404 Not Found` — Resource not found
- `500 Internal Server Error` — Unhandled exception

## Development

### Run with Swagger UI
```bash
dotnet run
# http://localhost:5000/swagger
```

### Debug
- Set breakpoints in Visual Studio Code or Visual Studio
- Run with `dotnet run` or F5

### Add a New Controller

1. Create controller class in `Controllers/`
2. Inherit from `ControllerBase`
3. Add `[ApiController]` and `[Route("api/[controller]")]`
4. Add `[Authorize(Roles = "...")]` if needed
5. Inject services via constructor
6. Define action methods with DTOs and validation

Example:
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Manager")]
public class MyController : ControllerBase
{
    private readonly IMyService _service;
    public MyController(IMyService service) => _service = service;

    [HttpGet]
    public async Task<IEnumerable<MyDto>> Get() => ...;
}
```

## Testing

See `FitnessCenter.Tests/` for controller and service unit tests.

## Deployment

- Publish: `dotnet publish -c Release`
- Output goes to `bin/Release/net8.0/publish/`
- Deploy to IIS, Docker, Azure App Service, Linux with systemd, etc.

## Security Checklist

- [ ] Change JWT key to a strong random string
- [ ] Set real SuperAdmin password in secrets
- [ ] Use environment variables for sensitive config
- [ ] Enable HTTPS in production
- [ ] Implement rate limiting
- [ ] Add request logging
- [ ] Use API versioning if planning for backward compatibility
- [ ] Document all endpoints
- [ ] Test with OWASP Top 10 vulnerabilities in mind