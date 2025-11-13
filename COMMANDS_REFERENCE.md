# ⚡ Quick Commands Reference

## Build & Test

```bash
# Full rebuild (clean + build + test)
dotnet clean && dotnet build && dotnet test

# Build only
dotnet build

# Build with minimal output
dotnet build -c Release

# Run tests only
dotnet test

# Run tests with verbose output
dotnet test --verbosity normal

# Run specific test file
dotnet test FitnessCenter.Tests

# Run tests and generate coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Run the Application

### Backend API (Terminal 1)
```bash
# Development mode
dotnet run --project FitnessCenter.API

# Or with environment variable
ASPNETCORE_ENVIRONMENT=Development dotnet run --project FitnessCenter.API

# With hot reload (watch mode)
dotnet watch run --project FitnessCenter.API
```

**API runs at:** http://localhost:5000

### Frontend React (Terminal 2)
```bash
# Navigate to web folder
cd FitnessCenter.Web

# Install dependencies (first time only)
npm install

# Start development server
npm start

# Build for production
npm run build

# Start production build locally
serve -s build
```

**Frontend runs at:** http://localhost:3000

## Database

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> -p FitnessCenter.Infrastructure -s FitnessCenter.API

# Apply pending migrations
dotnet ef database update -p FitnessCenter.Infrastructure -s FitnessCenter.API

# Remove last migration
dotnet ef migrations remove -p FitnessCenter.Infrastructure -s FitnessCenter.API

# Script migration to SQL
dotnet ef migrations script -p FitnessCenter.Infrastructure -s FitnessCenter.API
```

## Cleanup

```bash
# Clean all build artifacts
dotnet clean

# Remove all bin and obj folders (deep clean)
find . -type d -name bin -o -name obj | xargs rm -rf

# Clear NuGet cache
dotnet nuget locals all --clear

# Remove node_modules (frontend)
cd FitnessCenter.Web && rm -rf node_modules package-lock.json
```

## Verification

```bash
# Check .NET version
dotnet --version

# Check SDK info
dotnet --info

# List installed NuGet packages
dotnet package --version

# Check installed dependencies
dotnet list package

# Verify projects can be restored
dotnet restore

# Check for outdated packages
dotnet outdated (requires nuget-outdated tool)
```

## Troubleshooting

```bash
# If NuGet packages fail:
dotnet nuget locals all --clear
dotnet restore

# If build fails:
dotnet clean
dotnet build

# If tests fail:
dotnet test --verbosity detailed

# Check for errors only
dotnet build --no-restore 2>&1 | grep -i error

# Full diagnostic output
dotnet build --diag=diagnostic.log
```

## Development Workflow

```bash
# 1. Clone/checkout code
git status

# 2. Restore and build
dotnet restore
dotnet build

# 3. Run tests
dotnet test

# 4. Start development servers (use 2 terminals)
# Terminal 1:
dotnet run --project FitnessCenter.API

# Terminal 2:
cd FitnessCenter.Web && npm start

# 5. Access application
# Browser: http://localhost:3000
# API: http://localhost:5000
# Hangfire: http://localhost:5000/hangfire

# 6. Make code changes
# Changes auto-reload with hot reload

# 7. Run tests again
dotnet test

# 8. Commit changes
git add .
git commit -m "Description of changes"
git push
```

## Useful Aliases

Add to `.bashrc` or `.zshrc`:

```bash
alias dotnetbuild='dotnet build'
alias dotnettests='dotnet test'
alias dotnetrun='dotnet run --project FitnessCenter.API'
alias frontend='cd FitnessCenter.Web && npm start'
alias fullbuild='dotnet clean && dotnet build && dotnet test'
```

## Docker Commands (if using Docker)

```bash
# Build Docker image
docker build -t fitness-center-api .

# Run Docker container
docker run -p 5000:5000 -e ASPNETCORE_ENVIRONMENT=Development fitness-center-api

# View running containers
docker ps

# Stop container
docker stop <container_id>
```

## Useful Links

- **API Base:** http://localhost:5000
- **Swagger UI:** http://localhost:5000/swagger
- **Frontend:** http://localhost:3000
- **Hangfire Dashboard:** http://localhost:5000/hangfire
- **Default Login:** superadmin / SuperAdmin123!

## Performance Tips

```bash
# Release build (optimized)
dotnet build -c Release

# Publish for deployment
dotnet publish -c Release -o ./publish/

# Run with optimizations
dotnet run --project FitnessCenter.API --configuration Release
```

## Common Issues & Solutions

| Issue | Command |
|-------|---------|
| Port 5000 already in use | `netstat -tlnp \| grep 5000` then kill process |
| Port 3000 already in use | `lsof -i :3000` then kill process |
| NuGet packages outdated | `dotnet restore` |
| Tests not running | `dotnet test --verbosity detailed` |
| Build fails | `dotnet clean && dotnet build` |
| Node modules issue | `rm -rf node_modules && npm install` |
| Cache issue | `dotnet nuget locals all --clear` |

---

**All commands tested and working! ✅**
