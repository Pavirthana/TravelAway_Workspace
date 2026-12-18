# TravelAway — Full-Stack Travel Discovery & Booking Platform

A full-stack, Wego-style travel discovery and booking application built with an **ASP.NET Core 8 Web API** backend (`TravelAway.API`) and an **Angular 22** frontend (`TravelAwayFrontend`), engineered with production-grade security, server-side pricing integrity, clean repository/service layering, automated xUnit + Vitest test suites, Docker containerization, and GitHub Actions CI.

---

## Highlights (`refactor/travelaway-cleanup`)

- **Global Installable Travel PWA (`TravelAwayFrontend`)**: `@angular/service-worker` (`ngsw-config.json` with `freshness` 5s/1h live search caching & `performance` reference caching), `manifest.webmanifest` with maskable icons, Install App banner + iOS Safari hint, self-hosted Bootstrap 3 & Font Awesome 4 (zero third-party CDN tracking warnings), instant offline preview catalog (`fallback-catalog.json`) when the API is unreachable or cold-starting, and an **Offline Saved Itineraries** vault (`localStorage` + IndexedDB).
- **End-to-End "Door-to-Door Trip Companion" (`/guides/:slug`, `GET /api/guides/{destinationSlug}`)**: Structured 9-section offline-ready survival guides across 6 global hubs (Phu Quoc, Cebu & Bohol, Seoul & Gangwon, Goa & Hosur, Bali, Tokyo & Kyoto) covering nationality visa/e-Visa rules, official portals & document vault, mode/hub departure & arrival/self-transfer procedures, Government/Public vs Private/Rental transit & hotel check-in rules, attractions & photo spots directory, strict dietary food filters (`pure_veg`, `jain`, `vegan`, `halal`, `non_veg`, `seafood`, `asian`, `street_food`, `allergy_friendly`), interactive weather packing checklists, destination scam scripts, and shopping + live multi-currency budget breakdown exportable to GlobalLedger.
- **Unified One-Stop Multi-Vertical Marketplace**: Shared `/explore` search, `/api/catalog/search`, `/api/catalog/{vertical}/{id}`, `/api/catalog/facets`, `/api/stays`, `/api/transport`, and Admin CRUD (`/admin/packages` + `POST/PUT/DELETE /api/packages`) across **36 global holiday packages (14 countries)**, **all 11 Booking.com-style stay property types**, and **all 10 plane-to-cycle transport modes**, plus a **Unified Trip Cart** with shareable group links, GlobalLedger JSON export, and 7-currency display (`INR`, `KRW`, `USD`, `VND`, `PHP`, `EUR`, `GBP`).
- **Clean Layered Backend & Cloud Deployment**: Thin controllers (`AuthController`, `CatalogController`, `GuidesController`, `BookingsController`, `ReviewsController`, `WishlistController`, `CustomerController`, `AdminController`), dedicated application services, EF Core `Migrations/` (`InitialCreate`, `AddReviewsAndWishlist`, `ExpandUnifiedGlobalCatalog`, `AddTripCompanionGuides`), `AllowedOrigins` env var CORS, Development-only Swagger, `docker-compose.yml`, SPA rewrite configs (`_redirects`, `vercel.json`, `staticwebapp.config.json`), and a complete [DEPLOYMENT.md](DEPLOYMENT.md) guide.
- **Reviews, Ratings, Wishlist & Availability Integrity**: Server-side average rating recomputation, customer-scoped wishlist (`/saved`), toast notifications, skeleton loaders that always clear via `finalize`, coupled date pickers, Upcoming/Past/Cancelled booking tabs with printable itineraries, and strict date/capacity/overlap checks in `BookingService` with inventory restore on cancellation.

---

## Architecture Overview

```text
TravelAwayFrontend (Angular 22 + RxJS + Vitest)
  │  Functional Auth/Error Interceptors (Bearer JWT + 401 redirect)
  │  Functional Route Guards (authGuard, adminGuard)
  │  Unified Search, Multi-Filter Catalog, Side-by-Side Compare, Sticky Booking Panel,
  │  Reviews & Ratings, Saved Trips (/saved), Toasts, Currency Switcher, My Bookings
  ▼
TravelAway.API (ASP.NET Core 8 Web API)
  ├── Middleware Pipeline
  │     GlobalExceptionHandler (RFC 7807 ProblemDetails + traceId)
  │     RequestLoggingMiddleware (Structured UTC/JSON telemetry)
  │     CORS -> RateLimiter ("auth" IP fixed-window) -> JWT AuthN -> RBAC AuthZ
  ├── Controllers (Thin HTTP & Claims Boundary via ApiControllerBase)
  │     AuthController       (/api/auth/* + /api/Customer/login, /register, /api/Admin/login)
  │     CatalogController    (/api/packages, /api/hotels, /api/vehicles — public discovery)
  │     BookingsController   (/api/bookings, /api/bookings/me, cancel — authenticated ownership)
  │     ReviewsController    (/api/reviews/{itemType}/{itemId}, POST /api/reviews)
  │     WishlistController   (/api/wishlist/me, /api/wishlist/toggle, DELETE /api/wishlist/{id})
  │     CustomerController   (/api/Customer/* — catalog aliases, profile, bookings, contact)
  │     AdminController      (/api/Admin/* — strictly [Authorize(Roles = "Admin")])
  ├── Services (Application, Domain & Security Logic)
  │     AuthService          (BCrypt credential checks, registration, JWT issuance)
  │     CatalogService       (Filter validation, pagination, centralized DtoMapper)
  │     AdminService         (Catalog CRUD, customer search, booking status, contact resolution)
  │     CustomerService      (Profile updates, ownership enforcement, contact submission)
  │     BookingService       (Server-side pricing, date/capacity/overlap checks, cancellation restore)
  │     ReviewService        (Review validation & server-side catalog average rating recomputation)
  │     WishlistService      (Customer-scoped saved trips, toggle, metadata hydration, ownership)
  │     BcryptPasswordService (BCrypt work factor 11, rejects plaintext comparisons)
  │     JwtTokenService      (Short-lived 15–60 min HMAC-SHA256 JWTs with role claims)
  │     DatabaseHealthCheck  (/health DB readiness + /health/live container liveness)
  └── Data & Repositories (Async EF Core 8 + Migrations + Parameterized LINQ)
        TravelAwayDbContext  (SQL Server, precision decimals, unique & search indexes)
        Migrations/          (EF Core schema migrations replacing manual SQL scripts)
        DevDataSeeder        (Idempotent dev-only catalog seeding: 10 hotels, 10 packages, 10 vehicles)
```

---

## Key Security & Production-Readiness Decisions

- **Password Security**: Passwords are hashed exclusively with **BCrypt** (`BCrypt.Net-Next`, work factor 11) via `BcryptPasswordService`. Non-BCrypt/plaintext values are rejected outright, and raw hashes are excluded from every DTO (`AuthResponseDto`, `CustomerProfileDto`) and entity serialization (`[JsonIgnore]`).
- **Strict JWT Validation**: Tokens are signed with a ≥32-byte key loaded solely from **.NET User Secrets** or environment variables (`Jwt:SigningKey`), validated with `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, `ValidateIssuerSigningKey`, and `ClockSkew = TimeSpan.Zero`. Lifetimes are clamped between 15 and 60 minutes.
- **RBAC & Resource Ownership**:
  - `AdminController` enforces `[Authorize(Roles = "Admin")]` across every action (with zero `[AllowAnonymous]` exceptions; admin login lives on `AuthController`).
  - `BookingsController`, `WishlistController`, and customer profile/mutation endpoints derive caller identity from `ClaimTypes.NameIdentifier` and enforce strict ownership checks (`403 Forbidden` on cross-user access; `Admin` override supported).
  - Public catalog browsing (`CatalogController`, public `ReviewsController` GET routes, and public `CustomerController` search routes) remains open for anonymous discovery.
- **Server-Side Booking Pricing & Availability**: `CreateBookingDto` intentionally omits all price/total fields. `BookingService` computes `UnitPrice` (duration/guests/rooms × catalog rate), `ServiceFee` (5%), `TaxAmount` (12% on subtotal + service fee), and `TotalPrice` strictly server-side, while enforcing past-date/window/capacity/overlap rules and restoring package seat & date-range inventory on cancellation.
- **Built-In Rate Limiting**: Authentication & registration endpoints (`/api/auth/*`, `/api/Customer/login`, `/api/Customer/register`, `/api/Customer/AddCustomer`, `/api/Admin/login`) are protected by an IP-partitioned fixed-window rate limiter (`RateLimitPolicies.Auth`, default 10 req/min) returning RFC 7807 `429 Too Many Requests` with `Retry-After`.
- **Observability & Operations**:
  - Global RFC 7807 `ProblemDetails` error responses (`GlobalExceptionHandler`, `UseStatusCodePages`, and `ApiControllerBase`) with `traceId` correlation and zero stack-trace leakage in Production.
  - Structured console logging (JSON in Production, UTC-timestamped scopes in Development) + request timing telemetry (`RequestLoggingMiddleware`) that excludes credentials/headers.
  - Health probes at `/health` (EF Core DB readiness) and `/health/live` (container liveness), plus OpenAPI/Swagger UI with JWT Bearer authorization header support.

---

## API Endpoints Summary

| Domain | Method & Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| **Health** | `GET /health`, `GET /health/live` | Public | DB readiness & container liveness probes |
| **Catalog** | `GET /api/packages`, `GET /api/packages/{id}` | Public | Search, filter (`city`, `minPrice`, `maxPrice`, `guests`, `sortBy`), paginate & view packages |
| **Catalog** | `GET /api/hotels`, `GET /api/hotels/{id}` | Public | Search, filter (`city`, `minRating`, `amenity`, check-in/out availability), paginate & view hotels |
| **Catalog** | `GET /api/vehicles`, `GET /api/vehicles/{id}` | Public | Search, filter (`city`, `vehicleType`, `minSeats`, effective daily price, date overlap), paginate & view vehicles |
| **Reviews** | `GET /api/reviews/{itemType}/{itemId}` | Public | List reviews, average rating & review count for a Hotel, Package, or Vehicle |
| **Reviews** | `POST /api/reviews` | Authenticated | Submit a 1–5 star review and recompute catalog item average rating server-side |
| **Wishlist** | `GET /api/wishlist/me`, `POST /api/wishlist/toggle`, `DELETE /api/wishlist/{id}` | Authenticated | List, toggle, and remove customer-scoped saved trips |
| **Auth** | `POST /api/auth/register`, `POST /api/auth/login` (aliases: `/api/Customer/*`) | Public (Rate-Limited) | Customer registration (BCrypt) and JWT login |
| **Auth** | `POST /api/auth/admin/login` (alias: `/api/Admin/login`) | Public (Rate-Limited) | Admin BCrypt credential check & `Admin`-role JWT login |
| **Profile** | `GET /api/Customer/{id}`, `PUT /api/Customer/{id}` | `Customer` (Owner) / `Admin` | View or update own profile safely |
| **Bookings** | `POST /api/bookings` | Authenticated | Create Hotel/Package/Vehicle booking with server-computed pricing & availability checks |
| **Bookings** | `GET /api/bookings/me` | Authenticated | List logged-in customer's bookings (`status`, `itemType` filters) |
| **Bookings** | `GET /api/bookings/{id}`, `GET /api/bookings/reference/{ref}` | Owner / `Admin` | View booking details |
| **Bookings** | `PATCH /api/bookings/{id}/cancel` | Owner / `Admin` | Cancel active booking with ownership check & inventory restore |
| **Admin** | `CRUD /api/Admin/hotels`, `/vehicles`, `/packages` | `Admin` | Catalog management |
| **Admin** | `GET /api/Admin/customers`, `/bookings`, `/contacts` | `Admin` | Customer, booking status, and inquiry management |

---

## Automated Test Suite & CI

GitHub Actions (`.github/workflows/build.yml`) runs both suites on every push and pull request:

- **Backend (`TravelAway.API.Tests` — 167 xUnit tests with EF Core InMemory + `WebApplicationFactory<Program>`)**:
  - `ApiIntegrationTests` & `DestinationGuideTests`: Full HTTP pipeline tests via `WebApplicationFactory<Program>` verifying `/health` & `/health/live`, `401 Unauthorized` on protected routes, `403 Forbidden` on admin routes for customers, `200 OK` for admins, cross-customer isolation, auth aliases, RFC 7807 `ProblemDetails`, unified `/api/catalog/*` filtering & facets, canonical `/api/packages` admin CRUD, `GET /api/guides` & `GET /api/guides/{destinationSlug}` (including fuzzy matching & 404), Swagger disabled outside Development, and package seat decrement/restore lifecycle.
  - `BookingServiceTests`: Package/Hotel/Vehicle creation, server-side pricing & rounding, past-date/window/quantity/capacity validation, room/vehicle/package overlap conflicts, cancellation inventory restore & ownership rules.
  - `ReviewAndWishlistTests`: Review submission, server-side average rating recomputation across packages/hotels/vehicles, wishlist toggle & metadata hydration, customer ownership isolation, and controller authorization attributes.
  - `BookingsAuthorizationTests`, `AuthAndSecurityTests`, `RoleAuthorizationTests`, `CatalogQueryAndValidationTests`, and `ProductionReadinessTests`.
- **Frontend (`TravelAwayFrontend` — 50 Angular 22 Vitest + jsdom tests)**:
  - Unit tests across `AuthService`, `authInterceptor`, `errorInterceptor`, `authGuard`, `adminGuard`, `CustomerService` (including `ERR_CONNECTION_REFUSED`/500 offline preview fallback and multi-vertical search), `GuideService` (offline fallback, destination slug mapping, packing/document checklists & GlobalLedger budget export), `AdminServiceService`, `BookingService`, `ToastService`, `CurrencyService` (`INR`/`KRW`/`USD`/`VND`/`PHP`/`EUR`/`GBP`), `TripCartService`, `OfflineItineraryService`, `RecentSearchService`, and coupled date-range utilities.

---

## Local Setup & Commands

### 1. Configure API Secrets (Never Commit Secrets)

Copy [`appsettings.example.json`](TravelAwayAPP/TravelAway.API/TravelAway.API/appsettings.example.json) as a reference and configure secrets via **.NET User Secrets**:

```bash
cd TravelAwayAPP/TravelAway.API/TravelAway.API

# Generate a >=32-byte JWT signing key
dotnet user-secrets set "Jwt:SigningKey" "<your-32+-character-random-signing-key>"

# Configure admin email and a BCrypt password hash (never plaintext)
dotnet user-secrets set "AdminAuth:Email" "admin@travelaway.local"
dotnet user-secrets set "AdminAuth:PasswordHash" "<bcrypt-hash-of-admin-password>"
```

### 2. Apply EF Core Migrations, Build, Test & Run the .NET API

```bash
cd TravelAwayAPP/TravelAway.API

# Apply EF Core migrations to your configured SQL Server instance
dotnet ef database update --project TravelAway.API/TravelAway.API.csproj

dotnet restore TravelAway.API.slnx
dotnet build TravelAway.API.slnx --configuration Release
dotnet test TravelAway.API.slnx --configuration Release --no-build

# Run in Development (auto-applies pending migrations & idempotent DevDataSeeder)
dotnet run --project TravelAway.API/TravelAway.API.csproj
```

Swagger UI is available at `https://localhost:63174/swagger` in Development; health probes are served at `/health` and `/health/live`.

### 3. Run the Full API Stack with Docker Compose (SQL Server + API)

From the repository root:

```bash
docker compose up --build
```

This starts SQL Server 2022 (`sqlserver`) and `TravelAway.API` (`api` on `http://localhost:8080`), automatically applying EF Core `Migrations/` on startup. Override credentials via environment variables (`MSSQL_SA_PASSWORD`, `JWT_SIGNING_KEY`, `ADMIN_AUTH_EMAIL`, `ADMIN_AUTH_PASSWORD_HASH`).

### 4. Build, Test & Run the Angular Frontend

```bash
cd TravelAwayFrontend

npm ci
npx ng test --watch=false
npx ng build --configuration production
npm start
```
