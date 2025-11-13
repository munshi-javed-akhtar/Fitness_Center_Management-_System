# Getting Started — Step-by-Step Setup

Complete guide to build, restore dependencies, and run the entire system.

---

## 📋 Prerequisites

Before starting, ensure you have:

```bash
# Check .NET 8
dotnet --version
# Should output: 8.x.x or higher

# Check Node.js
node --version npm --version
# Should output: v16+ for both

# Check Git
git --version
# Should output: git version 2.x
```

If any are missing:
- **[.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)**
- **[Node.js 18+](https://nodejs.org/)**
- **[Git](https://git-scm.com/)**

---

## 🔧 Step 1: Restore .NET Dependencies

```bash
cd "Fitness Center Management System"

# Restore all NuGet packages
cd FitnessCenter.Core
dotnet restore
cd ..

cd FitnessCenter.Infrastructure
dotnet restore
cd ..

cd FitnessCenter.Application
dotnet restore
cd ..

cd FitnessCenter.API
dotnet restore
cd ..

cd FitnessCenter.Tests
dotnet restore
cd ..
```

**OR** — Restore all at once from solution root:
```bash
dotnet restore
```

---

## 🗄️ Step 2: Set Up Database

### Option A: InMemory (Quick Dev Testing)
No setup needed! The API uses InMemory database by default. Skip to Step 3.

### Option B: SQL Server Express (Recommended)

**Install SQL Server Express:**
- [Download](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Choose "Express" edition
- Use defaults during installation

**Update Connection String:**

Edit `FitnessCenter.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FitnessCenter;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Run Migrations:**
```bash
cd FitnessCenter.API

# Apply all migrations to database
dotnet ef database update -p ../FitnessCenter.Infrastructure -s .
```

Expected output:
```
info: 20251113000000_AddRefreshTokenEntity
info: 20251113000001_EnhanceReminderWithProcessing
Done. Database updated.
```

---

## 🛠️ Step 3: Build Solution

```bash
cd "Fitness Center Management System"

# Build entire solution
dotnet build

# Expected: Build succeeded
# (May show warnings about System.* packages — these are safe)
```

If build fails:
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

---

## ✅ Step 4: Run Tests (Optional)

```bash
cd "Fitness Center Management System"

# Run all unit tests
dotnet test ./FitnessCenter.Tests

# Expected: 8+ tests passed
```

Test output example:
```
Test Run Successful.
Total tests: 8
    Passed: 8
    Failed: 0
```

---

## 🚀 Step 5: Start Backend API

**Terminal 1:**
```bash
cd "Fitness Center Management System/FitnessCenter.API"

# Run with hot-reload enabled
dotnet watch run

# OR just run (without hot-reload)
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime
      Application started. Press Ctrl+C to stop.
```

### Verify API is Running

Open browser:
- **Swagger UI:** http://localhost:5000/swagger
- **Hangfire Dashboard:** http://localhost:5000/hangfire
- **Health Check:** http://localhost:5000/
  - Should show: "Fitness Center API is running"

---

## 💻 Step 6: Start Frontend

**Terminal 2:**
```bash
cd "Fitness Center Management System/FitnessCenter.Web"

# Install npm dependencies (first time only)
npm install

# Start development server with hot-reload
npm start
```

**Expected Output:**
```
Compiled successfully!
You can now view fitness-center-web in the browser.
Local: http://localhost:3000
```

Browser should automatically open to http://localhost:3000

---

## 🔑 Step 7: Login

On the Login page, enter:
- **Username:** `superadmin`
- **Password:** `SuperAdmin123!`

Click **Login**

**Expected:** Redirect to Dashboard page with navigation menu

---

## 🎯 Step 8: Explore Features

Once logged in, navigate to:

### 1. **Customers** (`/customers`)
- [ ] View list
- [ ] Click "+ Add Customer"
- [ ] Fill: Name, Email, Phone
- [ ] Click "Save"
- [ ] New customer appears in list
- [ ] Click "Edit" to modify
- [ ] Click "Delete" to remove

### 2. **Plans** (`/plans`)
- [ ] View list as cards
- [ ] Click "+ Add Plan"
- [ ] Fill: Name="Monthly", Duration=1, Price=50, Description="Monthly pass"
- [ ] Click "Save"
- [ ] Verify plan appears
- [ ] Click "Edit" to update pricing
- [ ] Click "Delete" to remove

### 3. **Memberships** (`/memberships`)
- [ ] View list
- [ ] Click "+ Start Membership"
- [ ] Select customer and plan
- [ ] Click "Save"
- [ ] Membership listed with status
- [ ] Click "Extend" to add months
- [ ] Click "Freeze" to pause

### 4. **Finance** (`/finance`)
- [ ] View KPI cards (Revenue, Expenses, Profit, Margin)
- [ ] View charts (Monthly breakdown)
- [ ] View table (Detailed numbers)
- [ ] Click "Download CSV" — file should download
- [ ] Click "Download JSON" — file should download
- [ ] Change year slider
- [ ] Click "Refresh"

---

## 🔄 Step 9: Test Token Refresh

To verify token refresh is working:

1. Keep browser developer console open (F12)
2. Navigate page to trigger new API call after ~1 minute idle
3. Check Network tab → should see refresh token exchange
4. API request succeeds with new token

---

## 🔍 Step 10: Monitor Background Jobs

1. Open **Hangfire Dashboard**: http://localhost:5000/hangfire
2. Click "Recurring Jobs"
3. View:
   - `reminder-expiry-job` (Daily)
   - `reminder-cleanup-job` (Weekly)
   - `reminder-retry-job` (Hourly)

To manually trigger a job:
- Click job name
- Click "Trigger now" button

---

## 🛑 Stopping Everything

### Stop Backend (Terminal 1):
```
Press Ctrl+C
```

### Stop Frontend (Terminal 2):
```
Press Ctrl+C
```

### Stop Everything:
```
Press Ctrl+C in both terminals
```

---

## 🐛 Troubleshooting

### Issue: "dotnet command not found"
**Solution:**
```bash
# Download and install .NET 8 SDK
# https://dotnet.microsoft.com/en-us/download/dotnet/8.0

# Verify installation
dotnet --version
```

### Issue: "npm: command not found"
**Solution:**
```bash
# Download and install Node.js 16+
# https://nodejs.org/

# Verify installation
npm --version
```

### Issue: "Cannot connect to database"
**Solution (InMemory):** 
- No setup needed, uses in-memory DB
- Data resets on app restart

**Solution (SQL Server):**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists or run migrations

### Issue: "API running but getting 401 Unauthorized"
**Solution:**
- Ensure you're logged in (token in localStorage)
- Check token not expired
- Try logout and login again
- Clear browser cache (Ctrl+Shift+Delete)

### Issue: "Frontend shows blank page"
**Solution:**
```bash
cd FitnessCenter.Web
npm install
npm start
```

### Issue: "Port 5000 or 3000 already in use"
**Solution (API on 5000):**
```bash
# Use different port
dotnet run --urls "http://localhost:5001"
# Update React API_URL in .env
```

**Solution (Frontend on 3000):**
```bash
# Use different port
PORT=3001 npm start
```

### Issue: "Tests failing"
**Solution:**
```bash
# Ensure all packages restored
dotnet restore

# Run tests with verbose output
dotnet test ./FitnessCenter.Tests --verbosity normal
```

---

## 📦 Useful Commands

### Backend
```bash
# Clean build artifacts
dotnet clean

# Restore packages
dotnet restore

# Build solution
dotnet build

# Run with hot-reload
dotnet watch run

# Run tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName -p FitnessCenter.Infrastructure -s FitnessCenter.API

# Update database
dotnet ef database update -p FitnessCenter.Infrastructure -s FitnessCenter.API

# View active database
dotnet ef dbcontext info -p FitnessCenter.Infrastructure -s FitnessCenter.API
```

### Frontend
```bash
# Install dependencies
npm install

# Start dev server
npm start

# Build for production
npm run build

# Run tests (if configured)
npm test

# Eject configuration (CAREFUL - not reversible)
npm run eject
```

---

## 📊 Expected Folder Structure After Setup

```
Fitness Center Management System/
├── FitnessCenter.Core/
│   ├── Entities/
│   ├── DTOs/
│   └── obj/, bin/ (build artifacts)
├── FitnessCenter.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   ├── Jobs/
│   ├── Migrations/
│   └── obj/, bin/
├── FitnessCenter.Application/
│   ├── Services/
│   ├── Validators/
│   └── obj/, bin/
├── FitnessCenter.API/
│   ├── Controllers/
│   ├── Properties/
│   ├── appsettings.json
│   ├── Program.cs
│   └── obj/, bin/
├── FitnessCenter.Web/
│   ├── src/
│   │   ├── pages/
│   │   ├── services/
│   │   ├── components/
│   │   └── App.js
│   ├── node_modules/ (created by npm install)
│   ├── package.json
│   └── public/
├── FitnessCenter.Tests/
│   ├── Services/
│   └── obj/, bin/
├── .github/
│   └── workflows/
├── PHASES_11-14_SUMMARY.md
├── INTEGRATION_GUIDE.md
├── README_COMPLETE.md
└── FitnessCenter.sln
```

---

## ✨ First Run Checklist

- [ ] Downloaded all prerequisites
- [ ] Ran `dotnet restore`
- [ ] Ran `dotnet build` (succeeded)
- [ ] Started backend: `dotnet run`
- [ ] Verified Swagger at http://localhost:5000/swagger
- [ ] Started frontend: `npm start`
- [ ] Logged in with superadmin / SuperAdmin123!
- [ ] Viewed dashboard
- [ ] Created test customer
- [ ] Created test plan
- [ ] Started test membership
- [ ] Viewed Finance dashboard
- [ ] Downloaded CSV export
- [ ] All working! 🎉

---

## 🚀 Next: Production Deployment

Once everything works locally:

1. **Update appsettings.Production.json:**
   - Change JWT key
   - Set SQL Server connection string
   - Configure email service
   - Set HTTPS requirement

2. **Run tests one final time:**
   ```bash
   dotnet test ./FitnessCenter.Tests
   ```

3. **Deploy to cloud:**
   - Azure App Service
   - AWS EC2
   - Heroku
   - DigitalOcean
   - Your own server

4. **Monitor:**
   - Application Insights
   - Sentry
   - DataDog

---

**You're all set! 🎉 Happy coding!**

For questions, check:
- `README_COMPLETE.md` — Full documentation
- `INTEGRATION_GUIDE.md` — How features work together
- `PHASES_11-14_SUMMARY.md` — Recent enhancements
- `FitnessCenter.API/README.md` — API reference
