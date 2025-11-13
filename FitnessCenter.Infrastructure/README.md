# FitnessCenter.Infrastructure

Data access layer: EF Core, repositories, UnitOfWork pattern, Dapper helpers, and background jobs.

## Key Components

### 1. DbContext (`Data/ApplicationDbContext.cs`)

- Inherits from `IdentityDbContext<IdentityUser>` for ASP.NET Core Identity integration
- Configures seeding of sample membership plans
- DbSets for all domain entities

### 2. Repository Pattern (`Repositories/`)

- **`IRepository<T>`** — Generic interface with standard CRUD operations
- **`EfRepository<T>`** — EF Core implementation
- **`IUnitOfWork`** — Transaction scope manager
- **`UnitOfWork`** — Coordinates multiple repositories within a single transaction

Usage:
```csharp
var repo = uow.Repository<Customer>();
var customers = await repo.GetAllAsync();
var customer = await repo.GetByIdAsync(1);
await repo.AddAsync(newCustomer);
repo.Update(customer);
await uow.SaveChangesAsync();
```

### 3. Dapper Helper (`Data/DapperHelper.cs`)

For calling stored procedures or raw SQL queries:

```csharp
var result = await DapperHelper.QueryAsync<T>(connection, "sp_MyStoredProc", param, CommandType.StoredProcedure);
```

### 4. Background Jobs (`Jobs/ReminderJobs.cs`)

Hangfire job that:
- Runs daily to check for memberships expiring within 7 days
- Creates reminders automatically

## Database Migrations

### Add a Migration

```bash
dotnet ef migrations add <MigrationName> \
  -p FitnessCenter.Infrastructure \
  -s FitnessCenter.API
```

### Apply Migrations

```bash
dotnet ef database update \
  -p FitnessCenter.Infrastructure \
  -s FitnessCenter.API
```

### Revert Last Migration

```bash
dotnet ef database update <PreviousMigrationName> \
  -p FitnessCenter.Infrastructure \
  -s FitnessCenter.API
```

## Seeding Data

Seeding happens in:
1. `ApplicationDbContext.OnModelCreating()` — EF Core seed for static data (plans)
2. `Program.cs` — Identity roles and SuperAdmin user seeded at startup

To add more seed data:
- Add it to `OnModelCreating()` for EF-managed entities
- Or create a separate seeder service and call from `Program.cs`

## Connection String Configuration

Set the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FitnessCenterDb;Integrated Security=true;"
  }
}
```

Or via environment variable:
```bash
set ConnectionStrings__DefaultConnection=<your-connection-string>
```

If empty, the API defaults to in-memory database for local development.

## Production Considerations

- Use SQL Server or PostgreSQL (not in-memory)
- Enable query logging and monitoring
- Index frequently queried columns (CustomerId, PlanId, EndDate on Membership)
- Implement soft-delete for customers if business rules require
- Regular database backups
- Connection pooling tuned for your workload
