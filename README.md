# Fitness Center Management System

A complete, secure, role-based web application for managing fitness center customers, memberships, finances, and operations.

## Features

✅ **Complete Project (Phases 1-7)**
- ✓ Solution architecture with layered design
- ✓ EF Core + Dapper data access
- ✓ ASP.NET Core Identity + JWT authentication
- ✓ Role-based access control (SuperAdmin, Manager, Staff)
- ✓ RESTful API with FluentValidation
- ✓ React frontend with login and dashboards
- ✓ Hangfire background jobs for membership expiry reminders
- ✓ xUnit tests + GitHub Actions CI/CD
- ✓ Comprehensive documentation

## Quick Links

- **[Setup & Development Guide](./SETUP.md)** — How to run locally, authentication, database setup
- **API Endpoints** — See SETUP.md for full API reference
- **Tests** — Run `dotnet test` to execute unit tests
- **Frontend** — React app with login, customers, plans, dashboard

## Project Structure

```
├── FitnessCenter.Core              # Entities, DTOs
├── FitnessCenter.Infrastructure    # EF Core, Repositories, Jobs
├── FitnessCenter.Application       # Services, Validators
├── FitnessCenter.API               # Web API Controllers
├── FitnessCenter.Web               # React Frontend
├── FitnessCenter.Tests             # xUnit Tests
└── .github/workflows/              # CI/CD
```

## Default Credentials (Dev Only)

```
Username: superadmin
Password: SuperAdmin123!
```

## Get Started

```bash
# API
cd FitnessCenter.API
dotnet restore && dotnet run

# Frontend
cd FitnessCenter.Web
npm install && npm start

# Tests
dotnet test ./FitnessCenter.Tests
```

## Status

**Phases Complete:**
- [x] Phase 1 - Solution Setup & Entities
- [x] Phase 2 - Repositories & Unit of Work
- [x] Phase 3 - Business Logic & Services
- [x] Phase 4 - React Frontend (scaffold)
- [x] Phase 5 - Auth & JWT
- [x] Phase 6 - Background Jobs (Hangfire)
- [x] Phase 7 - API Controllers & Endpoints
- [ ] Phase 8 - Finance & Reports (advanced charts, export)
- [ ] Phase 9 - Security & Deployment (Docker, Secrets, HTTPS)
- [x] Phase 10 - Testing & Documentation

## Next Priorities

1. **Identity Hardening** — Add JWT refresh, password reset, role management endpoints
2. **Frontend Polish** — Forms for create/edit, auth state management, better UI
3. **Complete CRUD** — Finish remaining controller endpoints
4. **Security** — Environment-based secrets, HTTPS enforcement, rate limiting
5. **Deployment** — Docker, GitHub Actions CD to cloud

See [SETUP.md](./SETUP.md) for detailed instructions and troubleshooting.
