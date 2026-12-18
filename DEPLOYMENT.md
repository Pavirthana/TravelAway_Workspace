# TravelAway Global Deployment Guide

This guide covers local development, EF Core migrations & catalog seeding, Docker containerization, and global HTTPS deployment for **TravelAway.API** (ASP.NET Core 8) and **TravelAwayFrontend** (Angular 22 Progressive Web App).

---

## 1. Prerequisites

- **.NET 8 SDK** (`8.0+`) and `dotnet-ef` (`dotnet tool install --global dotnet-ef`)
- **Standalone Node.js** (`22.x` LTS or `24.15+` — on Windows install standalone `C:\Program Files\nodejs` rather than Visual Studio's bundled MSBuild Node runtime)
- **SQL Server 2022** (or Azure SQL / Docker container)

---

## 2. Local Build, Database Migration & Seeding

### Backend (`TravelAway.API`)

Configure local secrets via **.NET User Secrets** (never commit secrets):

```bash
cd TravelAwayAPP/TravelAway.API/TravelAway.API

dotnet user-secrets set "Jwt:SigningKey" "<32+-character-random-signing-key>"
dotnet user-secrets set "AdminAuth:Email" "admin@travelaway.local"
dotnet user-secrets set "AdminAuth:PasswordHash" "<bcrypt-hash-of-admin-password>"
```

Apply EF Core migrations, run tests, and start the API:

```bash
cd TravelAwayAPP/TravelAway.API

# Apply schema migrations (includes ExpandUnifiedGlobalCatalog)
dotnet ef database update --project TravelAway.API/TravelAway.API.csproj

# Build & run all unit + integration tests
dotnet build TravelAway.API.slnx --configuration Release
dotnet test TravelAway.API.slnx --configuration Release --no-build

# Run in Development (auto-applies pending migrations & idempotent DevDataSeeder:
# 36 global packages across 14 countries, all 11 stay property types, and all 10 transport modes)
dotnet run --project TravelAway.API/TravelAway.API.csproj
```

> **Note:** Swagger UI is strictly enabled in `Development` only (`/swagger`). In `Production`, end users never see Swagger while `/health` and `/health/live` remain available for readiness/liveness probes.

### Frontend PWA (`TravelAwayFrontend`)

```bash
cd TravelAwayFrontend

npm ci
npx ng test --watch=false
npm run build -- --configuration production

# Local development server (points to https://localhost:63174/api via environment.ts)
npm start
```

Production builds automatically:
- Swap `src/environments/environment.ts` → `src/environments/environment.prod.ts`
- Generate `ngsw.json` and `ngsw-worker.js` from `ngsw-config.json`
- Emit `manifest.webmanifest`, standard & maskable PNG icons, bundled Bootstrap 3 + Font Awesome 4 (zero third-party CDN tracking warnings), `assets/fallback-catalog.json`, and SPA rewrite files (`_redirects`, `staticwebapp.config.json`).

---

## 3. Deploying `TravelAway.API` Globally (Azure App Service / Render / Railway / Docker)

### Required Environment Variables (Production)

| Variable | Example / Description |
| :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | SQL Server / Azure SQL connection string |
| `Jwt__SigningKey` | Cryptographically random signing key (≥ 32 chars) |
| `Jwt__Issuer` | `TravelAway.API` |
| `Jwt__Audience` | `TravelAway.Frontend` |
| `AdminAuth__Email` | Admin login email |
| `AdminAuth__PasswordHash` | BCrypt work-factor-11 hash of admin password |
| `AllowedOrigins` | Comma-separated HTTPS frontend origins, e.g. `https://travelaway.pages.dev,https://travelaway.app` |

### Option A: Docker / Docker Compose (Any Cloud Container Host)

```bash
# Local full-stack container test (SQL Server 2022 + TravelAway.API on :8080)
docker compose up --build

# Or build the standalone production API image for Render / Railway / Azure Container Apps
docker build -f TravelAwayAPP/TravelAway.API/Dockerfile -t travelaway-api:latest TravelAwayAPP/TravelAway.API
```

### Option B: Render / Railway / Azure App Service

1. Connect the GitHub repository (`Pavirthana/TravelAway_Workspace`).
2. Select **Docker** deployment with:
   - **Dockerfile path:** `TravelAwayAPP/TravelAway.API/Dockerfile`
   - **Build context:** `TravelAwayAPP/TravelAway.API`
3. Set all required environment variables from the table above (including `AllowedOrigins=https://<your-pwa-domain>`).
4. Configure the cloud platform health check path to **`/health`** (or `/health/live`).
5. Run EF Core migrations against your production database before opening traffic:
   ```bash
   ConnectionStrings__DefaultConnection="<prod-sql-conn>" \
     dotnet ef database update --project TravelAwayAPP/TravelAway.API/TravelAway.API/TravelAway.API.csproj
   ```

---

## 4. Deploying `TravelAwayFrontend` PWA Globally (Cloudflare Pages / Vercel / Azure Static Web Apps)

1. Point `TravelAwayFrontend/src/environments/environment.prod.ts` `apiBaseUrl` to your deployed HTTPS API URL (e.g., `https://api.yourdomain.com/api`) — or inject `window.__TRAVELAWAY_API_URL__` before boot if using a single artifact across staging/prod.
2. Build output directory: **`TravelAwayFrontend/dist/TravelAwayFrontend/browser`**
3. Build command: **`npm ci && npm run build -- --configuration production`**
4. SPA Fallback Rewrites are already included:
   - **Cloudflare Pages / Netlify**: `public/_redirects` (`/* /index.html 200`)
   - **Vercel**: `TravelAwayFrontend/vercel.json` (rewrites non-asset routes to `/index.html`, sets `no-cache` for `ngsw-worker.js` and `manifest.webmanifest`)
   - **Azure Static Web Apps**: `public/staticwebapp.config.json` (`navigationFallback` excluding `/icons/*`, `/assets/*`, `/ngsw-worker.js`, `/manifest.webmanifest`)

### CLI Quick Deploy Examples

```bash
# Cloudflare Pages
cd TravelAwayFrontend
npx wrangler pages deploy dist/TravelAwayFrontend/browser --project-name travelaway-pwa

# Vercel
cd TravelAwayFrontend
npx vercel --prod
```

Once deployed over HTTPS, users anywhere in the world can open the single URL, install TravelAway onto their phone or desktop home screen via the **Install App** banner (or iOS Safari *Share → Add to Home Screen*), browse all packages/stays/transport with instant offline preview fallback if the API is cold-starting, and view saved itineraries offline.
