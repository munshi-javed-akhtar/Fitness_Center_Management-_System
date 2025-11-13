# Integration Guide — Phases 11-14

This guide shows how all the new features integrate together in the Fitness Center Management System.

---

## 🔀 Authentication Flow (Phase 11)

### Sequence Diagram: Login & Token Refresh

```
Client                    API                    Database
  |                        |                         |
  |--- POST /token/login ---|                        |
  |                        |--- Find user          |
  |                        |<--- User found --------|
  |                        |--- Gen tokens          |
  |                        |--- Save RefreshToken --|
  |<-- access + refresh ---|                        |
  |                        |                        |
  | [60 min later]         |                        |
  |--- POST /token/refresh-|                        |
  |     (old refresh token)|                        |
  |                        |--- Validate token    |
  |                        |<--- Token valid ------|
  |                        |--- Revoke old        |
  |                        |--- Issue new token   |
  |                        |--- Save new token  --|
  |<-- new access token ---|                        |
  |                        |                        |
  | [User logs out]        |                        |
  |--- POST /token/logout -|                        |
  |     (refresh token)    |                        |
  |                        |--- Mark revoked     |
  |                        |<-- Updated ---------|
  |<-- Success ------------|                        |
```

### Implementation in Frontend

```javascript
// services/api.js — Token refresh interceptor
const api = axios.create({ baseURL: 'http://localhost:5000' });

api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      const refreshToken = localStorage.getItem('fc_refresh_token');
      return api.post('/api/token/refresh', { refreshToken })
        .then(res => {
          localStorage.setItem('fc_token', res.data.accessToken);
          localStorage.setItem('fc_refresh_token', res.data.refreshToken);
          // Retry original request with new token
          error.config.headers.Authorization = `Bearer ${res.data.accessToken}`;
          return api(error.config);
        });
    }
    throw error;
  }
);
```

### Password Reset Flow

```
User                    Frontend              API                  DB
  |                      |                     |                   |
  | [Forgot Password]    |                     |                   |
  |-- Enter email ------->|                     |                   |
  |                      |-- POST /forgot-pw -->|                   |
  |                      |                  |-- Find user -------->|
  |                      |                  |<-- Found ------------|
  |                      |                  |-- Gen token          |
  |                      |<-- Token returned|                      |
  |                      |                     |                   |
  | [Receives email] *   |                     |                   |
  | [Clicks link] *      |                     |                   |
  |-- Enter new pwd ----->|                     |                   |
  |                      |-- POST /reset-pw -->|                   |
  |                      |   (userId, token)   |-- Validate token |
  |                      |                  |<-- Valid -----------|
  |                      |                  |-- Update password   |
  |                      |<-- Success -------|                    |
  | [Try new login] ----->|-- POST /login ----->|-- Check pwd ------>
  |                      |<-- Tokens returned --|                 |
  | [Access granted]     |                     |                   |
```

* = Email service integration (Phase 16 enhancement)

---

## 🎨 CRUD Forms Integration (Phase 12)

### Component Hierarchy

```
App.js
├── Navbar (links to pages)
├── Routes
│   ├── /customers → Customers.js
│   │   ├── FormComponents (Modal, FormGroup, Alert)
│   │   ├── useForm hook
│   │   └── API calls (create, update, delete)
│   │
│   ├── /plans → Plans.js
│   │   └── Same pattern as Customers
│   │
│   └── /memberships → Memberships.js
│       ├── FormSelect (dropdown for customer/plan)
│       └── Multiple modals (create, extend)
│
└── FormComponents.js (shared library)
    ├── Modal
    ├── FormGroup
    ├── FormSelect
    ├── Alert
    └── useForm (hook)
```

### API Client Pattern

```javascript
// services/api.js organization
├── AUTH
│   ├── login()
│   ├── refreshToken()
│   └── logout()
├── CUSTOMERS
│   ├── fetchCustomers()
│   ├── createCustomer()
│   ├── updateCustomer()
│   └── deleteCustomer()
├── PLANS
│   ├── fetchPlans()
│   ├── createPlan()
│   └── deletePlan()
├── MEMBERSHIPS
│   ├── startMembership()
│   ├── freezeMembership()
│   └── extendMembership()
└── ... (Visits, Expenses, Reminders, Finance)
```

### Form Validation Flow

```
User Input                Component              Backend
   |                        |                      |
   |-- Fill form -------->|                        |
   |                     |-- useForm.handleChange |
   |                     |   (local state update) |
   |                     |                        |
   |-- Submit -------->|-- onSubmit ------->|-- Validate (FluentValidation)
   |                    |                  |-- Success: 200
   |                    |<-- Response ------|-- Error: 400 + details
   |                    |                        |
   |<-- Show modal or close                       |
   |                    |-- reset form           |
```

### Example: Create Customer Form

```javascript
// pages/Customers.js
const form = useForm(
  { name: '', email: '', phone: '' },
  async (values) => {
    const res = await createCustomer(values, token);
    setAlertMessage('Customer created!');
    form.reset();
  }
);

// Render
<Modal isOpen={isModalOpen} onSubmit={form.handleSubmit}>
  <FormGroup
    label="Name"
    name="name"
    value={form.values.name}
    onChange={form.handleChange}
    error={form.errors.name}
  />
  {/* More fields... */}
</Modal>
```

---

## 🔄 Background Jobs Enhancement (Phase 13)

### Job Execution Timeline

```
Midnight (UTC)
  |
  └─> CreateExpiryReminders() runs
       |
       ├─> Fetch all memberships
       ├─> Filter: EndDate in next 7 days
       ├─> Check: Already reminded today? (ProcessedDate check)
       ├─> Skip if yes (DUPLICATE PREVENTION)
       ├─> Create Reminder {
       │    Message: "[REMINDER] Membership expiring in X days",
       │    ProcessedDate: NOW (today),
       │    MembershipId: membership.id,
       │    ProcessAttempts: 1
       │   }
       ├─> Log: "Created reminder for membership 42"
       ├─> Log: "Job complete: Success: 5, Errors: 0"
       └─> Save to database

Every Sunday (UTC)
  |
  └─> CleanupOldReminders() runs
       |
       ├─> Fetch all reminders
       ├─> Filter: NOT completed AND Date < 30 days ago
       ├─> Mark each as completed
       ├─> Log: "Cleaned up 12 old reminders"
       └─> Save to database

Every Hour
  |
  └─> RetryFailedReminders() runs
       |
       ├─> Fetch all reminders
       ├─> Filter: NOT completed AND ProcessAttempts > 0 AND < 3
       ├─> For each:
       │    ├─> ProcessAttempts++
       │    ├─> ProcessedDate = NOW
       │    └─> Log: "Retrying reminder 42, attempt 2"
       ├─> Log: "Retried 3 reminders"
       └─> Save to database
```

### Monitoring via Hangfire

```
Dashboard: http://localhost:5000/hangfire
├── Jobs
│   ├── reminder-expiry-job (scheduled)
│   │   └── Status: Success (1s duration)
│   │   └── Last run: Today 00:00:05 UTC
│   │
│   ├── reminder-cleanup-job (scheduled)
│   │   └── Status: Success (2s duration)
│   │   └── Last run: Sunday 00:00:10 UTC
│   │
│   └── reminder-retry-job (scheduled)
│       └── Status: Success (0.5s duration)
│       └── Last run: 2 minutes ago
│
└── Recurring Jobs
    └── View all with cron expressions
```

### Deduplication Logic

```csharp
// ReminderJobs.cs — Duplicate Prevention

var existingReminders = await reminderRepo.GetAllAsync();

// Get reminders created TODAY
var todayReminders = existingReminders
  .Where(r => r.ProcessedDate.HasValue && 
              r.ProcessedDate.Value.Date == DateTime.UtcNow.Date)
  .ToList();

// Extract membership IDs already reminded today
var membershipIdsWithReminders = todayReminders
  .Select(r => r.MembershipId)
  .ToHashSet();

// Skip memberships already reminded today
var upcomingExpiries = allMemberships
  .Where(m => m.EndDate >= DateTime.UtcNow && 
              m.EndDate <= DateTime.UtcNow.AddDays(7))
  .Where(m => !membershipIdsWithReminders.Contains(m.Id))  // ← DEDUP CHECK
  .ToList();
```

---

## 📊 Finance Dashboard Data Flow (Phase 14)

### Component Architecture

```
Finance.js (page)
├── State: [year, summaries, kpis]
├── On mount: loadData(year)
│   └── fetchFinanceSummary(year, token)
│       └── GET /api/finance/monthly/{year}
│           └── Returns: [{month, revenue, expenses, profit}...12]
│
├── Calculate KPIs locally:
│   ├── totalRevenue = sum(revenue)
│   ├── totalExpenses = sum(expenses)
│   ├── totalProfit = sum(profit)
│   └── profitMargin = (profit / revenue) * 100
│
├── Render:
│   ├── KPICard (Top 4 cards)
│   ├── SimpleChart (3x charts)
│   ├── DetailedTable (monthly breakdown)
│   └── Export buttons
│
└── Export options:
    ├── CSV: /api/finance/export/csv?year=2024
    ├── JSON: /api/finance/export/json?year=2024
    └── KPIs: /api/finance/kpis?year=2024
```

### Data Transformation

```
Raw Data (API)              Processed                   Rendered
─────────────               ──────────                  ────────
month: 1                    Jan, $5000 revenue,         [KPI Cards]
revenue: 5000       ──>     25% margin          ──>    [Charts]
expenses: 3750              ↑ 15% vs last month         [Table]
profit: 1250

month: 2
...
```

### Chart Rendering

```javascript
// SimpleChart component

const monthNames = ['Jan', 'Feb', ..., 'Dec'];

const revenueChartData = summaries.map((s, idx) => ({
  label: monthNames[idx],
  value: s.revenue,
  color: '#28a745'  // green
}));

// Render bars
data.map((item, idx) => (
  <div
    style={{
      height: (item.value / maxValue) * 250,  // proportional
      backgroundColor: item.color
    }}
  />
))
```

### Export Process

```
GET /api/finance/export/csv?year=2024
  |
  ├─> Fetch: summaries = await GetMonthlySummaryAsync(2024)
  ├─> Build CSV:
  │    Month,Revenue,Expenses,Profit,ProfitMargin%
  │    1,5000.00,3750.00,1250.00,25.00
  │    2,5100.00,3800.00,1300.00,25.49
  │    ...
  ├─> Encode: UTF-8
  ├─> Set headers: Content-Type: text/csv
  └─> Return: File download (finance-report-2024.csv)
```

---

## 🔗 Full User Journey Example

### Scenario: Manager Creates Plan and Membership

```
Manager logs in to http://localhost:3000
  |
  |-- POST /api/token/login (superadmin/password)
  |   └─> Receives: accessToken (JWT, 60min), refreshToken (db)
  |
  |-- Navigate to /plans page
  |   └─> GET /api/plans (header: Bearer accessToken)
  |   └─> Display: Monthly ($50), Quarterly ($140), Annual ($500)
  |
  |-- Click "+ Add Plan"
  |   └─> Open Modal
  |       ├─ Name: "Student Plan"
  |       ├─ Duration: 6
  |       ├─ Price: 200
  |       └─ Description: "Discounted for students"
  |
  |-- Click "Save"
  |   └─> POST /api/plans (header: Bearer accessToken)
  |   └─> Backend validates with CreatePlanDtoValidator
  |   └─> Success: 201 Created
  |   └─> Modal closes, list refreshes
  |
  |-- Navigate to /memberships page
  |   └─> GET /api/memberships
  |   └─> Display: existing memberships
  |
  |-- Click "+ Start Membership"
  |   └─> Open Modal (FormSelect for customer + plan)
  |   └─> GET /api/customers (for dropdown)
  |   └─> GET /api/plans (for dropdown)
  |
  |-- Select: Customer="John Doe", Plan="Student Plan"
  |   └─> Click "Save"
  |   └─> POST /api/memberships/start?customerId=1&planId=4
  |   └─> Backend: Create membership(customerId=1, planId=4)
  |   └─> Success: 201 Created
  |
  |-- Navigate to /finance page
  |   └─> GET /api/finance/monthly/2024
  |   └─> Display: KPIs + Charts + Table
  |   └─> Click "Download CSV"
  |   └─> GET /api/finance/export/csv?year=2024
  |   └─> Browser: Downloads "finance-report-2024.csv"
  |
  |-- [60 min passes]
  |   └─> AccessToken expires
  |
  |-- Try to navigate to /customers
  |   └─> GET /api/customers (old token in header)
  |   └─> 401 Unauthorized
  |   └─> Axios interceptor catches 401
  |   └─> POST /api/token/refresh (refreshToken in body)
  |   └─> Server validates refreshToken, issues new tokens
  |   └─> Interceptor: Retry original GET /api/customers (new token)
  |   └─> Success: Customers list displayed
  |
  |-- Click "Logout"
  |   └─> POST /api/token/logout (refreshToken)
  |   └─> Server: Mark refreshToken as revoked
  |   └─> Clear localStorage (tokens)
  |   └─> Redirect to /login
  |
  └─> Idle for 24 hours
      └─> Hangfire: CreateExpiryReminders() runs
          ├─> Finds John's membership expiring in 4 days
          ├─> Checks: Not reminded today? ✓
          ├─> Creates: Reminder { message, ProcessedDate, MembershipId }
          └─> Next day: Same membership checked, already reminded today, SKIPPED ✓
```

---

## 🧩 Cross-Phase Integration Points

| Phase | Depends On | Integrates With |
|-------|-----------|-----------------|
| 11 (Auth) | Core, Infrastructure | All phases (12, 13, 14) require auth headers |
| 12 (CRUD) | Auth (11) | Uses API endpoints, relies on token refresh |
| 13 (Jobs) | Core, Infrastructure | Reads/writes Reminders entity, uses logging |
| 14 (Finance) | Core, Services | Reads calculated summaries, integrates charts |

---

## 📝 Configuration Integration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""  // Used by EF Core migrations
  },
  "AdminUser": {
    "UserName": "superadmin",
    "Email": "superadmin@local",
    "Password": "SuperAdmin123!"  // Used at startup seeding
  },
  "Jwt": {
    "Key": "...",  // Used by AuthService for token signing
    "Issuer": "FitnessCenter",
    "Audience": "FitnessCenterClients",
    "ExpireMinutes": 60  // Token lifetime
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"  // Used by ReminderJobs logging
    }
  }
}
```

### Frontend Environment
```
.env (create in FitnessCenter.Web)
REACT_APP_API_URL=http://localhost:5000
```

---

## ✅ Verification Checklist

After implementing all phases:

- [ ] Login works with token + refresh token
- [ ] Can create/edit/delete customers
- [ ] Can create/edit/delete plans
- [ ] Can start/extend/freeze memberships
- [ ] Access token refresh before expiry
- [ ] Password reset flow works
- [ ] Hangfire jobs running (check dashboard)
- [ ] No duplicate reminders created
- [ ] Finance dashboard shows KPIs and charts
- [ ] CSV export downloads
- [ ] All tests pass: `dotnet test`

---

**All phases integrated and working together! 🎉**
