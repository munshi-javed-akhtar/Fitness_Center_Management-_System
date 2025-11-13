# Fitness Center Frontend

React-based web UI for the Fitness Center Management System.

## Quick Start

```bash
# Install dependencies
npm install

# Start development server (http://localhost:3000)
npm start

# Build for production
npm run build
```

## Pages

- **Login** — Authenticate with username and password; stores JWT in localStorage
- **Dashboard** — Overview (placeholder)
- **Customers** — List all customers (requires Manager+ role)
- **Plans** — List all membership plans (requires Manager+ role)

## API Integration

The app calls the backend API (default: `http://localhost:5000`).

Set `REACT_APP_API_URL` environment variable to override:

```bash
REACT_APP_API_URL=https://api.example.com npm start
```

## Architecture

```
src/
├── pages/          # Page components (Login, Dashboard, Customers, Plans)
├── services/       # API client (axios)
├── App.js          # Router and nav
└── index.js        # Entry point
```

## Authentication Flow

1. User logs in on `/` (Login page)
2. Token is stored in `localStorage` (key: `fc_token`)
3. Protected pages read token from localStorage and use it in Authorization header
4. If token missing, API returns 401 Unauthorized

## Development

- **Styling:** Bootstrap CSS (included via package.json)
- **Routing:** React Router v6
- **HTTP Requests:** Axios

## Build & Deploy

```bash
# Production build
npm run build

# Output: build/ folder (static files)
# Deploy to:
# - AWS S3 + CloudFront
# - Netlify / Vercel
# - GitHub Pages
# - Azure Static Web Apps
```

## Environment Variables

- `REACT_APP_API_URL` — Backend API base URL (default: `http://localhost:5000`)

## Troubleshooting

**CORS errors:**
- Ensure backend API has CORS enabled (add `services.AddCors()` in Program.cs if needed)

**Token not being sent:**
- Check browser console → Application → Local Storage for `fc_token`

**Login fails:**
- Verify backend is running and credentials are correct
- Check API at http://localhost:5000/swagger

## Future Enhancements

- [ ] Form validation for create/edit screens
- [ ] Better auth state management (Context API / Redux)
- [ ] Charts for finance dashboard (Chart.js / Recharts)
- [ ] Date pickers for memberships
- [ ] Responsive design improvements
- [ ] Dark mode
- [ ] Mobile optimization
