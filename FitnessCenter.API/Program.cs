using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FitnessCenter.Infrastructure.Data;
using FitnessCenter.Infrastructure.Repositories;
using FitnessCenter.Application.Services;
using FitnessCenter.Application.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Hangfire;
using Hangfire.MemoryStorage;
using FitnessCenter.Infrastructure.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var configuration = builder.Configuration;
var services = builder.Services;

// DbContext: Use SQL Server if connection string provided, otherwise use InMemory for quick dev runs
var conn = configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(conn))
{
    services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(conn));
}
else
{
    services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("FitnessCenterDb"));
}

// Identity
services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Repositories / UoW
services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<ReminderJobs>();

// Application services
services.AddScoped<ICustomerService, CustomerService>();
services.AddScoped<IPlanService, PlanService>();
services.AddScoped<IMembershipService, MembershipService>();
services.AddScoped<IVisitService, VisitService>();
services.AddScoped<IExpenseService, ExpenseService>();
services.AddScoped<IReminderService, ReminderService>();
services.AddScoped<IFinanceService, FinanceService>();
services.AddScoped<IAuthService, AuthService>();

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

// FluentValidation
services.AddFluentValidationAutoValidation();
services.AddValidatorsFromAssemblyContaining<FitnessCenter.Application.Validators.CreateCustomerDtoValidator>();

// Authentication - JWT
var jwtKey = configuration["Jwt:Key"] ?? "ReplaceThisWithASecureKeyForProductionChangeNow";
var jwtIssuer = configuration["Jwt:Issuer"] ?? "FitnessCenter";
var jwtAudience = configuration["Jwt:Audience"] ?? "FitnessCenterClients";

services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Hangfire (in-memory storage for demo)
services.AddHangfire(config => config.UseMemoryStorage());
services.AddHangfireServer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Hangfire dashboard (dev)
app.UseHangfireDashboard();

// register our ReminderJobs service for DI (ensure this was registered before Build)
// (we already added services via 'services' earlier) — ensure ReminderJobs is registered
services.AddScoped<ReminderJobs>();

// schedule recurring jobs for reminder management
RecurringJob.AddOrUpdate<ReminderJobs>("reminder-expiry-job", job => job.CreateExpiryReminders(), Cron.Daily);
RecurringJob.AddOrUpdate<ReminderJobs>("reminder-cleanup-job", job => job.CleanupOldReminders(), Cron.Weekly);
RecurringJob.AddOrUpdate<ReminderJobs>("reminder-retry-job", job => job.RetryFailedReminders(), Cron.Hourly);

app.MapGet("/", () => "Fitness Center API is running");
app.MapControllers();

// Seed roles and SuperAdmin
using (var scope = app.Services.CreateScope())
{
    var servicesScoped = scope.ServiceProvider;
    try
    {
        var roleMgr = servicesScoped.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = servicesScoped.GetRequiredService<UserManager<IdentityUser>>();
        var cfg = servicesScoped.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

        // Ensure roles
        string[] roles = new[] { "SuperAdmin", "Manager", "Staff" };
        foreach (var r in roles)
        {
            var exists = await roleMgr.RoleExistsAsync(r);
            if (!exists) await roleMgr.CreateAsync(new IdentityRole(r));
        }

        // Ensure admin user
        var adminUserName = cfg["AdminUser:UserName"] ?? cfg["AdminUser:Email"] ?? "superadmin";
        var adminEmail = cfg["AdminUser:Email"] ?? "superadmin@local";
        var adminPassword = cfg["AdminUser:Password"] ?? "SuperAdmin123!";

        var admin = await userMgr.FindByNameAsync(adminUserName);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = adminUserName, Email = adminEmail, EmailConfirmed = true };
            var res = await userMgr.CreateAsync(admin, adminPassword);
            if (res.Succeeded)
            {
                await userMgr.AddToRoleAsync(admin, "SuperAdmin");
            }
            else
            {
                var logger = servicesScoped.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>().CreateLogger("Seed");
                logger.LogWarning("Failed to create admin user: {Errors}", string.Join(';', res.Errors));
            }
        }
        else
        {
            // ensure role
            if (!await userMgr.IsInRoleAsync(admin, "SuperAdmin"))
                await userMgr.AddToRoleAsync(admin, "SuperAdmin");
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>().CreateLogger("Seed");
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
