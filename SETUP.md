# Fitness Center Management System - Setup & Development Guide

## Project Overview

A secure, role-based web application for managing fitness center customers, memberships, finances, and operations.

**Tech Stack:**
- **Backend:** ASP.NET Core 8.0, EF Core with Dapper support
- **Frontend:** React 18
- **Database:** SQL Server (or InMemory for development)
- **Authentication:** ASP.NET Core Identity + JWT
- **Jobs:** Hangfire (recurring reminders for expiring memberships)
- **Testing:** xUnit + Moq

## Quick Start

### Prerequisites

- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Node.js 18+** ([download](https://nodejs.org/))
- **SQL Server** (optional; InMemory DB is used by default for local dev)

### Run the API Locally

```bash
# From project root
cd FitnessCenter.API

# Restore packages
dotnet restore

# Run (uses InMemory DB by default)
dotnet run
```

- **Swagger UI:** http://localhost:5000/swagger (Development only)
- **Hangfire Dashboard:** http://localhost:5000/hangfire
- **Root endpoint:** http://localhost:5000/

### Run Tests

```bash
# From project root
dotnet test ./FitnessCenter.Tests
```

### Run the React Frontend

```bash
# From project root
cd FitnessCenter.Web

# Install dependencies
npm install

# Start development server (http://localhost:3000)
npm start
```

## Authentication

### Default Credentials (Development Only)

```
Username: superadmin
Password: SuperAdmin123!
```

### Login & Get JWT Token

```bash
curl -X POST http://localhost:5000/api/token/login \
  -H "Content-Type: application/json" \
  -d '{"username":"superadmin","password":"SuperAdmin123!"}'
```

Response:
```json
{
  "token": "eyJhbGc...",
  "expires": "2025-11-13T21:00:00Z"
}
```

### Use Token in Subsequent Requests

```bash
curl -H "Authorization: Bearer <token>" http://localhost:5000/api/customers
```

## Roles & Permissions

| Role      | Customers | Plans | Memberships | Visits | Expenses | Reminders | Finance |
|-----------|-----------|-------|-------------|--------|----------|-----------|---------|
| SuperAdmin| ✓         | ✓     | ✓           | ✓      | ✓        | ✓         | ✓       |
| Manager   | ✓         | ✓     | ✓           | ✓      | ✓        | ✓         | ✓       |
| Staff     | -         | -     | -           | ✓      | ✓        | -         | -       |

## Database Setup (SQL Server)

### Add Connection String

Edit `FitnessCenter.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FitnessCenterDb;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### Create & Seed Database

```bash
# Install dotnet-ef if needed
dotnet tool install --global dotnet-ef

# Add migration (from project root)
dotnet ef migrations add InitialCreate \
  -p FitnessCenter.Infrastructure \
  -s FitnessCenter.API

# Apply migration
dotnet ef database update \
  -p FitnessCenter.Infrastructure \
  -s FitnessCenter.API
```

## Project Structure

```
FitnessCenter.Solution/
├── FitnessCenter.Core/              # Entities, DTOs, enums
├── FitnessCenter.Infrastructure/    # EF Core, Repositories, Dapper, Jobs
├── FitnessCenter.Application/       # Services, Validators, business logic
├── FitnessCenter.API/               # ASP.NET Core Web API, Controllers
├── FitnessCenter.Web/               # React frontend
├── FitnessCenter.Tests/             # xUnit tests
└── .github/workflows/               # CI/CD (GitHub Actions)
```

## Key Features

### 1. Customer Management
- Add, edit, list customers
- Block/unblock renewal

### 2. Membership Plans
- CRUD operations
- Membership start, freeze, extend

### 3. Visits Tracking
- Record gym check-ins
- View visit history

### 4. Expense Tracking
- CRUD for expenses
- Category filtering

### 5. Reminders & Notifications
- Automatic job checks memberships expiring within 7 days
- Create & mark reminders complete

### 6. Finance Dashboard
- Monthly revenue, expenses, profit
- Annual summaries

## API Endpoints

### Authentication
- `POST /api/token/login` — Login and get JWT

### Customers (requires Manager+ role)
- `GET /api/customers` — List all
- `GET /api/customers/{id}` — Get by ID
- `POST /api/customers` — Create
- `PUT /api/customers/{id}` — Update
- `POST /api/customers/{id}/blockRenewal` — Block/unblock renewal

### Plans (requires Manager+ role)
- `GET /api/plans` — List all
- `GET /api/plans/{id}` — Get by ID
- `POST /api/plans` — Create
- `PUT /api/plans/{id}` — Update
- `DELETE /api/plans/{id}` — Delete

### Memberships (requires Manager+ role)
- `POST /api/memberships/start?customerId=1&planId=2` — Start membership
- `POST /api/memberships/{id}/freeze` — Freeze
- `POST /api/memberships/{id}/extend?months=3` — Extend

### Visits (requires Staff+ role)
- `GET /api/visits/customer/{customerId}` — Get customer visits
- `POST /api/visits/customer/{customerId}/record` — Record a visit

### Expenses (requires Staff+ role)
- `GET /api/expenses` — List all
- `POST /api/expenses` — Create
- `DELETE /api/expenses/{id}` — Delete

### Reminders (requires Manager+ role)
- `GET /api/reminders/upcoming` — Get upcoming incomplete reminders
- `POST /api/reminders` — Create reminder
- `POST /api/reminders/{id}/complete` — Mark complete

### Finance (requires Manager+ role)
- `GET /api/finance/monthly/{year}` — Get monthly summary for a year

## Testing

### Unit Tests

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "ClassName=CustomerServiceTests"

# With coverage (requires coverlet)
dotnet test /p:CollectCoverage=true
```

### Available Test Classes

- `CustomerServiceTests` — Tests for customer CRUD
- `PlanServiceTests` — Tests for plan operations
- `ReminderServiceTests` — Tests for reminder logic

## Security Notes

⚠️ **Development Only**
- The JWT signing key in `appsettings.json` is a placeholder
- SuperAdmin password is stored in plain text
- Hangfire uses in-memory storage

**For Production:**
1. Use a strong, randomly generated JWT key (min 32 characters)
2. Store secrets in environment variables or a secrets manager (Azure Key Vault, AWS Secrets Manager)
3. Switch Hangfire to Redis or SQL Server storage
4. Enable HTTPS only
5. Implement password hashing and salting
6. Add rate limiting and request validation
7. Use a real SMTP server for email notifications

## Troubleshooting

### Port Already in Use

```bash
# Change port in launchSettings.json or use environment variable
set ASPNETCORE_URLS=http://localhost:6000
```

### Database Connection Error

- Ensure SQL Server is running
- Check connection string in `appsettings.json`
- Verify database exists

### Token Expired

- Tokens expire after the time set in `Jwt:ExpireMinutes` (default: 60 minutes)
- Obtain a new token by logging in again

### Hangfire Job Not Running

- Check that the job is correctly registered in `Program.cs`
- Hangfire Dashboard shows job history at `/hangfire`

## Deployment

### Docker (Coming Soon)
```bash
docker build -t fitnesscenter-api .
docker run -p 5000:5000 fitnesscenter-api
```

### GitHub Actions CI/CD

- Push to `main` or `develop` triggers build + test + publish
- See `.github/workflows/dotnet.yml` for details

## Contributing

1. Create a feature branch
2. Write tests for new code
3. Ensure all tests pass: `dotnet test`
4. Push and create a pull request

## Future Enhancements

- [ ] JWT refresh token flow
- [ ] Password reset via email
- [ ] Email notifications for membership expiry
- [ ] Mobile app (MAUI)
- [ ] Barcode-based check-in
- [ ] Advanced reporting and analytics
- [ ] Multi-gym support
- [ ] Billing integration (Stripe/PayPal)

## License

MIT

## Support

For questions or issues, open a GitHub issue or contact the development team.
