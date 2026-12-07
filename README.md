# Qaryati — Villages, Heritage & Geographic Intelligence API

[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)](https://learn.microsoft.com/aspnet/core/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17%20(local%20Docker)-336791)](https://www.postgresql.org/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10-512BD4)](https://learn.microsoft.com/ef/core/)

**Qaryati** (قريتي) is a layered ASP.NET Core Web API for managing and exploring villages and their geographical, historical, cultural, demographic, economic, and public-service information. In addition to CRUD operations, it provides analytics and algorithms for graph traversal, location search, route optimization, clustering, anomaly detection, population analysis, and heritage preservation prioritization.

**Repository:** [ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE](https://github.com/ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE)  
**Project directory:** `Qaryati/`  
**Deployed API (MonsterASP):** `http://besho122.runasp.net`  
**Production endpoint verified on December 7, 2026:** [`GET /api/v1/villages`](http://besho122.runasp.net/api/v1/villages) → `200 OK`, JSON response from PostgreSQL.

> **Deployment status as of December 7, 2026:** The live API and Neon PostgreSQL connectivity were verified. Swagger was still returning `404` at `/swagger/v1/swagger.json`, and HTTPS was failing during the TLS handshake. These are deployment follow-ups, **not** confirmed resolved items. Do not send passwords, JWTs, or other secrets over HTTP.

---

## Contents

> **Guide:** Start with the executive overview for project context, then use the API reference, developer playbook and production handbook below for implementation and operational work.

1. [Project goals](#project-goals)
2. [Features](#features)
3. [Technology stack](#technology-stack)
4. [Architecture and repository structure](#architecture-and-repository-structure)
5. [Prerequisites](#prerequisites)
6. [Quick start (local .NET)](#quick-start-local-net)
7. [Docker development](#docker-development)
8. [Configuration and environment variables](#configuration-and-environment-variables)
9. [Database design and migrations](#database-design-and-migrations)
10. [API endpoints and usage](#api-endpoints-and-usage)
11. [Authentication and authorization](#authentication-and-authorization)
12. [Algorithms, analytics and background processing](#algorithms-analytics-and-background-processing)
13. [Testing and CI](#testing-and-ci)
14. [Production deployment: GitHub → MonsterASP → Neon](#production-deployment-github--monsterasp--neon)
15. [Deployment verification and troubleshooting](#deployment-verification-and-troubleshooting)
16. [Security and operational considerations](#security-and-operational-considerations)
17. [Development workflow](#development-workflow)
18. [Current status and next steps](#current-status-and-next-steps)

---

## Project goals

Qaryati aims to provide a structured and extensible platform for information about Palestinian villages, including:

- **Village information:** names, descriptions, governorates, coordinates and associated records.
- **History and heritage:** historical events, timelines, heritage sites, cultural characteristics and source attribution.
- **Population and services:** demographic records, growth, forecasting, density, public facilities and economic activities.
- **Geographic intelligence:** spatial lookup, route calculation, recommendation, village relationships and graph analysis.
- **Data quality and operations:** validated data imports, asynchronous processing, job status, audit-related domain models and automated tests.

The project is **API-first**; Swagger/OpenAPI and Apidog are intended for exploration and testing rather than constituting a separate user-facing website.

## Features

### Core data management

- Villages: listing, pagination/query options, details, creation and deletion.
- Village names, images and geographic locations.
- Village-to-village relationships.
- Historical events and historical timelines.
- Heritage sites and heritage-preservation prioritization.
- Population records and associated analytical operations.
- Public facilities, economic activities and information sources.
- Governorate-level reports and facility distribution.
- CSV and JSON bulk-import infrastructure, validation and duplicate detection.

### Advanced features

| Area | Implemented components / techniques |
|---|---|
| Village graph | BFS, DFS, BFS shortest path, weak/strong connected components, directed cycle detection |
| Routing | Nearest-neighbor route ordering, 2-opt refinement, straight-line and driving route cost providers |
| Clustering | K-means and DBSCAN |
| Geographic anomaly detection | Invalid coordinates, duplicate coordinates, isolated villages, statistical outliers |
| Population growth | Interval and annualized growth strategies |
| Population forecasting | Linear regression and exponential forecasting |
| Population density | Exact-year and as-of-year strategies |
| Historical timelines | Decade-based and gap-based grouping |
| Heritage prioritization | Weighted scoring and sensitivity analysis |
| Recommendations | Village recommendation service and repository |
| Background work | Persistent jobs, retry/lease processing, job-status endpoint, bulk import and governorate analytics job handlers |

> A component's presence in the repository does not imply every input scenario or production integration has been end-to-end validated. Some features need external credentials (for example, Google Routes).

## Technology stack

| Layer / purpose | Technology |
|---|---|
| Runtime | **.NET 10**, ASP.NET Core Web API |
| Language | C# |
| ORM | Entity Framework Core with **Npgsql** |
| Database | PostgreSQL; hosted production database on **Neon** |
| Authentication | ASP.NET Core Identity + JWT Bearer tokens |
| Authorization | Role-based authorization (`Admin`, `Editor`, etc., according to domain roles) |
| Validation | FluentValidation |
| API documentation | Swashbuckle / Swagger / OpenAPI |
| External maps | Google Maps Routes API integration |
| Dependency injection | Built-in ASP.NET Core DI |
| Background processing | ASP.NET Core hosted worker + persistent PostgreSQL job records |
| Local containers | Docker, Docker Compose, PostgreSQL 17 image |
| CI | GitHub Actions: formatting, build, tests |
| Source control | Git + GitHub; protected `main` branch and pull requests |
| Web hosting | **MonsterASP.NET FreeSite**, Git-based .NET build/publish |
| API testing | Swagger UI, curl, Apidog |

## Architecture and repository structure

The project separates HTTP handling, business rules, contracts, persistence, and domain concepts.

```text
ADVANCED-SOFTWARE/
└── Qaryati/
    ├── Qaryati.slnx
    ├── Dockerfile
    ├── compose.yaml
    ├── .env.example
    ├── DOCKER.md
    ├── .github/workflows/ci.yml
    ├── src/
    │   ├── Qaryati.Api/
    │   │   ├── Controllers/
    │   │   ├── Auth/
    │   │   ├── Exceptions/
    │   │   ├── Program.cs
    │   │   ├── appsettings.json
    │   │   └── Qaryati.csproj
    │   ├── Qaryati.Application/
    │   │   ├── Services/
    │   │   ├── Validation/
    │   │   ├── Jobs/
    │   │   ├── Imports/
    │   │   ├── VillageGraph/
    │   │   ├── Routes/
    │   │   ├── Clustering/
    │   │   └── ...
    │   ├── Qaryati.Contracts/
    │   │   ├── DTO/Requests/
    │   │   ├── DTO/Responses/
    │   │   └── Enums/
    │   ├── Qaryati.Domain/
    │   │   ├── Villages/
    │   │   ├── History/
    │   │   ├── Heritage/
    │   │   ├── Geography/
    │   │   ├── Population/
    │   │   ├── Jobs/
    │   │   └── ...
    │   └── Qaryati.Infrastructure/
    │       ├── Persistence/
    │       │   ├── QaryatiDbContext.cs
    │       │   └── Migrations/
    │       ├── Repositories/
    │       ├── Identity/
    │       ├── Jobs/
    │       ├── Imports/
    │       ├── GoogleMaps/
    │       └── DependencyInjection.cs
    ├── tests/
    │   ├── Qaryati.Api.IntegrationTests/
    │   ├── Qaryati.Application.UnitTests/
    │   ├── Qaryati.ArchitectureTests/
    │   ├── Qaryati.Domain.UnitTests/
    │   └── Qaryati.Infrastructure.IntegrationTests/
    └── performance/
```

### Responsibilities

- **API:** routing, HTTP semantics, authentication middleware, Swagger and exception handling.
- **Application:** use cases, service interfaces, algorithms, validation and job handlers.
- **Contracts:** public request/response DTOs and API-facing enums.
- **Domain:** entities and domain-oriented rules.
- **Infrastructure:** EF Core, PostgreSQL persistence, repositories, Identity, maps client, storage and background worker.
- **Tests:** unit, integration, architecture and migration-oriented checks.

### Typical request flow

```text
HTTP client / Apidog / Swagger
             |
             v
      ASP.NET Core API
       Controller / DTO
             |
             v
       Application layer
       Services / Validation
       Strategies / Algorithms
             |
             v
      Repository interfaces
             |
             v
    Infrastructure repositories
        EF Core / Npgsql
             |
             v
           PostgreSQL
```

## Prerequisites

For running the project without Docker:

- .NET **10 SDK** (`dotnet --version`).
- PostgreSQL instance (local, Docker, or another development database).
- `dotnet-ef` CLI tool matching your EF Core major version.
- Optional: Docker Desktop and Docker Compose.
- Optional: Google Maps Routes API key for driving-route functionality.

On macOS, Linux or Windows, use a terminal in the `Qaryati/` directory.

## Quick start (local .NET)

### 1. Clone the repository

```bash
git clone https://github.com/ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE.git
cd ADVANCED-SOFTWARE/Qaryati
```

### 2. Restore and build

```bash
dotnet restore Qaryati.slnx
dotnet build Qaryati.slnx
```

### 3. Configure local secrets

Use .NET User Secrets for local development; **never commit passwords or signing keys**.

```bash
dotnet user-secrets set \
  "ConnectionStrings:QaryatiDatabase" \
  "Host=localhost;Port=5432;Database=qaryati;Username=qaryati;Password=YOUR_LOCAL_PASSWORD" \
  --project src/Qaryati.Api

dotnet user-secrets set \
  "Jwt:Key" \
  "REPLACE_WITH_A_SECURE_RANDOM_SIGNING_KEY_AT_LEAST_32_CHARACTERS" \
  --project src/Qaryati.Api
```

Ensure the target database already exists. If starting from an empty database, apply existing migrations (see [Database design and migrations](#database-design-and-migrations)).

### 4. Run the API

```bash
dotnet run --project src/Qaryati.Api --launch-profile http
```

Development profile URLs in the repository:

- HTTP: `http://localhost:5107`
- HTTPS: `https://localhost:7111` (when using the `https` launch profile and a working development certificate)
- Swagger: `http://localhost:5107/swagger`
- OpenAPI JSON: `http://localhost:5107/swagger/v1/swagger.json`

On macOS:

```bash
open http://localhost:5107/swagger
```

## Docker development

The repository includes a **multi-stage Dockerfile** and Compose setup:

- **`db`** runs `postgres:17` using a persistent named volume.
- **`api`** builds and runs the .NET 10 Web API on local port **8080**.
- The containerized API connects to the **local Compose database**, not Neon.

```bash
cd Qaryati
cp .env.example .env
```

Edit `.env` with strong **local-only** values for `POSTGRES_PASSWORD`, `Jwt__Key`, `Jwt__Issuer`, and `Jwt__Audience`.

Start PostgreSQL:

```bash
docker compose up -d db
```

Create an idempotent migrations script and apply it to **the local Docker database only**:

```bash
dotnet ef migrations script --idempotent \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api \
  --output migrations-local.sql

docker exec -i qaryati-db \
  psql -v ON_ERROR_STOP=1 -U qaryati -d qaryati < migrations-local.sql

rm migrations-local.sql
```

Build and start the API:

```bash
docker compose up -d --build api
```

Access [`http://localhost:8080/swagger`](http://localhost:8080/swagger).

Useful commands:

```bash
docker compose ps
docker compose logs --tail=100 api
docker compose down
```

`docker compose down` retains database volumes. **`docker compose down -v` deletes the local PostgreSQL volume and its data.**

## Configuration and environment variables

ASP.NET Core maps environment-variable double underscores (`__`) to configuration colons (`:`). For example:

```text
ConnectionStrings__QaryatiDatabase → ConnectionStrings:QaryatiDatabase
Swagger__Enabled                  → Swagger:Enabled
```

| Variable / configuration key | Purpose | Requirement |
|---|---|---|
| `ConnectionStrings__QaryatiDatabase` | Npgsql PostgreSQL connection string | **Required** for startup |
| `Jwt__Key` | JWT signing secret | Required for working JWT issuance/verification |
| `Jwt__Issuer` | JWT issuer (default config: `Qaryati`) | Configure consistently |
| `Jwt__Audience` | JWT audience (default config: `QaryatiClients`) | Configure consistently |
| `Jwt__ExpirationMinutes` | JWT lifetime (default config: `60`) | Optional override |
| `SeedAdmin__Email` | Optional initial admin email | Optional; needed for admin seeding |
| `SeedAdmin__Password` | Optional initial admin password | Optional; needed for admin seeding |
| `GoogleMaps__ApiKey` | Google Routes API authentication | Needed for routes requiring Google APIs |
| `GoogleMaps__RoutesApiUrl` | Google Routes endpoint | Default in `appsettings.json` |
| `Swagger__Enabled` | Enable Swagger in non-development environments | Set `true` if deliberately exposing production docs |
| `ASPNETCORE_ENVIRONMENT` | `Development` or `Production` | Host-dependent |

Example **production configuration names only** (not real values):

```dotenv
ConnectionStrings__QaryatiDatabase=Host=YOUR_NEON_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_SECRET;SSL Mode=Require
Jwt__Key=REPLACE_WITH_NEW_LONG_RANDOM_SECRET
Jwt__Issuer=Qaryati
Jwt__Audience=QaryatiClients
Swagger__Enabled=true
SeedAdmin__Email=OPTIONAL_ADMIN_EMAIL
SeedAdmin__Password=OPTIONAL_STRONG_PASSWORD
GoogleMaps__ApiKey=OPTIONAL_API_KEY
```

**Never put real production secrets in README, source control, screenshots, issue comments or shared Apidog environments.** Rotate exposed credentials and invalidate affected signing keys. Use HTTPS before executing authentication requests against production.

### Swagger configuration

`src/Qaryati.Api/Program.cs` currently enables Swagger when developing **or** when `Swagger:Enabled` is true:

```csharp
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

A successful deployment build does **not** prove this environment variable was injected into the running site. Verify runtime settings and restart/redeploy as necessary.

## Database design and migrations

### Database environments

| Environment | Database | Notes |
|---|---|---|
| Local development | PostgreSQL locally or through Docker Compose | Isolated development data; local Compose image is PostgreSQL 17 |
| Production | **Neon PostgreSQL** | Cloud-hosted PostgreSQL used by the MonsterASP deployment |
| CI / automated tests | Test-specific configuration / fixtures | Do not point tests at production unless explicitly designed and safe |

EF Core DbContext: `src/Qaryati.Infrastructure/Persistence/QaryatiDbContext.cs`.

Key persisted domains include villages, names, locations, images, historical events, heritage, population records, facilities, economic activities, information sources, Identity users/roles, and background jobs. Tables and SQL objects should be treated as defined by EF Core migrations rather than by this README alone.

### Important migrations

| Migration | Purpose |
|---|---|
| `20261026073818_InitialCreate` | Initial schema |
| `20261026074633_AddUniqueVillageSlug` | Unique village slug |
| `20261027143605_AddIdentity` | Identity schema |
| `20261028121141_FixVillageNameSource` | Village name/source relationship fix |
| `20261028185704_AddVillageImages` | Village images |
| `20261113161049_AddHistoricalEventSource` | Historical event source |
| `20261125072930_ConfigureVillageRelationships` | Village relationships |
| `20261202065704_AddGovernorateAnalyticsViews` | Governorate analytics materialized views |
| `20261204105727_AddBackgroundJobs` | `BackgroundJobs` table, constraints and indexes |

The analytics migration creates materialized views `governorate_analytics` and `governorate_facility_distribution` with unique indexes. Materialized views need appropriate refresh logic when underlying data changes; the application includes a governorate analytics job handler.

The real `AddBackgroundJobs` migration creates job metadata, payload/status/progress, retry counts, lease tracking, completion information and indexes (including owner/idempotency-key uniqueness).

### EF Core commands

```bash
# List migrations and identify pending ones
dotnet ef migrations list \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api

# Inspect whether model changes are pending
dotnet ef migrations has-pending-model-changes \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api

# Generate an inspectable, idempotent SQL script
dotnet ef migrations script --idempotent \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api \
  --output migrations.sql

# Apply migrations ONLY to the intentionally configured target database
dotnet ef database update \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api
```

**Production migration safety:** Back up/branch the Neon database first, confirm which connection string the command uses, inspect pending migrations and the generated SQL, and avoid destructively resetting `__EFMigrationsHistory`.

### December 2026 migration incident and resolution

A local, **empty** migration named `20261207170635_AddBackgroundJobs` was created and recorded on Neon before the latest upstream migrations were pulled. The upstream repository already contained the earlier, **actual** table-creating migration `20261204105727_AddBackgroundJobs`. These shared the same C# class name and initially produced duplicate-class build errors.

The empty migration class was renamed locally to avoid the duplicate, while preserving its migration ID/history. The actual earlier migration was then applied. Neon verified the `BackgroundJobs` table exists and production EF Core logs showed successful `UPDATE` and `SELECT ... FOR UPDATE SKIP LOCKED` commands.

**Important for future maintainers:** A December 7 marker migration may be present in the deployment branch in addition to the December 4 migration. Preserve migration-history consistency; inspect the exact branch and database state before removing, rebasing or changing these files.

Verify in Neon SQL Editor:

```sql
SELECT "MigrationId"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";

SELECT to_regclass('public."BackgroundJobs"') AS background_jobs_table;
```

Expected for the second query after migration: a non-null relation name.

## API endpoints and usage

### Base URLs

- **Local (HTTP profile):** `http://localhost:5107`
- **Docker:** `http://localhost:8080`
- **MonsterASP production (HTTP currently verified):** `http://besho122.runasp.net`
- **Intended HTTPS address:** `https://besho122.runasp.net` (**TLS problem unresolved at last test**)

The application uses versioned routes under `/api/v1/`. The following are **verified directly from controller code**, not guesses about all route patterns.

| Method | Route | Purpose | Access |
|---|---|---|---|
| `GET` | `/api/v1/villages` | Paginated/searchable village listing | Public |
| `GET` | `/api/v1/villages/{id}` | Village detail | Public |
| `POST` | `/api/v1/villages` | Create village | `Admin` or `Editor` |
| `DELETE` | `/api/v1/villages/{id}` | Delete village | `Admin` |
| `POST` | `/api/v1/auth/register` | Register account | Public route |
| `POST` | `/api/v1/auth/login` | Authenticate and receive JWT | Public route |
| `POST` | `/api/v1/auth/users/{userId}/roles` | Assign user role | `Admin` |
| `GET` | `/api/v1/auth/users/{userId}/roles` | List user's roles | `Admin` |
| `GET` | `/api/v1/auth/users/{userId}/roles/{role}` | Test role assignment | `Admin` |
| `PUT` | `/api/v1/auth/users/{userId}/roles` | Replace role assignments | `Admin` |
| `DELETE` | `/api/v1/auth/users/{userId}/roles/{role}` | Remove role | `Admin` |
| `GET` | `/api/v1/jobs/{jobId}` | Get owned background-job status | Authenticated |

Additional API controller areas are present for analytics, imports, locations, routes, village images and names, village relationships, population analytics/forecast/density, information sources, economy, facilities, heritage, history, recommendations, clustering, anomaly detection and graph operations. Refer to their controller attributes or the generated OpenAPI document for their exact methods and paths.

### Example: get villages

```bash
curl -i http://localhost:5107/api/v1/villages
```

Example response shape from the live production endpoint (abbreviated):

```json
{
  "items": [
    {
      "id": 17,
      "name": "Duplicate Test Village",
      "slug": "bulk-dup-internal-20261130-a",
      "governorate": "Nablus",
      "description": "Test",
      "createdAtUtc": "2026-11-30T12:37:41.316576Z",
      "updatedAtUtc": "2026-11-30T12:37:41.316576Z"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 18,
  "totalPages": 2
}
```

`18` was the observed live count on **December 7, 2026**, not a permanent data guarantee.

### Swagger / OpenAPI

- Local UI: `http://localhost:5107/swagger`
- Local JSON: `http://localhost:5107/swagger/v1/swagger.json`
- Production UI (once enabled): `https://besho122.runasp.net/swagger`
- Production JSON (once enabled): `https://besho122.runasp.net/swagger/v1/swagger.json`

**The production URL above is a target, not a claim that Swagger currently works.** At the last test, its HTTP equivalent returned `404`, and TLS failed on HTTPS.

### Apidog

Once HTTPS and Swagger work:

1. Import the live OpenAPI JSON from `/swagger/v1/swagger.json` in Apidog.
2. Set an Apidog environment base URL to `https://besho122.runasp.net`.
3. Use the Bearer authentication scheme for protected endpoints.
4. Keep credentials and tokens in private environment variables, not shared collections.

Until OpenAPI works, public endpoints can be added manually. **Do not use HTTP to test login or any authenticated action.**

## Authentication and authorization

The API uses **ASP.NET Core Identity** and **JWT Bearer** authentication.

- `POST /api/v1/auth/register` registers users.
- `POST /api/v1/auth/login` returns an authentication response on valid credentials.
- Privileged endpoints declare role requirements via `[Authorize(Roles = "...")]`.
- Swagger defines an HTTP Bearer security scheme.
- `IdentitySeeder.SeedAsync()` ensures configured role names exist at startup and optionally seeds an admin user.

Optional administrative seeding:

```text
SeedAdmin__Email=<a controlled admin email>
SeedAdmin__Password=<strong secret>
```

If either value is missing, the startup warning `SeedAdmin settings not configured; skipping admin seed.` is expected. This does **not** mean the API database is unavailable. A seeded account is only created when the configured email is not already present; seeding is not a general password-reset mechanism.

Use HTTPS and secret storage before enabling administrative operations on a public host.

## Algorithms, analytics and background processing

### Geographic algorithms

- **BFS / DFS:** graph exploration through village relationship graphs.
- **Shortest path:** BFS-based path discovery in the graph representation.
- **Connected components:** both weak and strongly connected components.
- **Directed-cycle detection:** identifying cycles in directed relationship data.
- **Nearest neighbor + 2-opt:** initial route ordering and iterative improvement.
- **Cost providers:** straight-line computation or Google Routes-based driving cost, subject to API configuration.
- **K-means / DBSCAN:** grouping villages using available geographic features.
- **Anomaly strategies:** check for invalid, duplicated, isolated or statistically unusual locations.

### Analytical operations

- **Governorate analytics:** materialized aggregates over village counts, latest population, area/density, facilities and source coverage.
- **Population analytics:** interval and annualized growth.
- **Population forecasting:** linear regression and exponential approaches.
- **Population density:** exact recorded year versus as-of-year selection.
- **Historical timelines:** group by decade or identify gaps.
- **Heritage priority:** weighted scoring plus sensitivity analysis.

### Background jobs

The database-backed worker runs as an ASP.NET Core hosted service. Its responsibilities include:

1. Recover timed-out leased jobs and apply retry/failure rules.
2. Select eligible jobs ordered by schedule and creation time.
3. Claim work using PostgreSQL row locking (`FOR UPDATE SKIP LOCKED`).
4. Execute registered handlers, including bulk imports and governorate analytics.
5. Persist status, progress, attempts, result or errors.

The `BackgroundJobs` table includes an owner/idempotency key uniqueness constraint, attempt limits and lease fields. Authentication is required to access the job-status route.

**Resource note:** The worker polls frequently even when there are no pending jobs. Logs of repeated successful SQL commands are expected and are not automatically evidence of an error. On resource-limited FreeSite hosting, monitor worker overhead and database request volume.

The current inspected `DependencyInjection.cs` registers the worker unconditionally:

```csharp
services.AddHostedService<BackgroundJobWorker>();
```

A `BackgroundJobs__WorkerEnabled` setting does **not** disable it unless conditional registration has explicitly been implemented and deployed.

## Testing and CI

The solution contains these five test projects:

- `Qaryati.Api.IntegrationTests`
- `Qaryati.Application.UnitTests`
- `Qaryati.ArchitectureTests`
- `Qaryati.Domain.UnitTests`
- `Qaryati.Infrastructure.IntegrationTests`

Test coverage includes API behavior, validation, services, imports, persistence, identity, migrations, architectural constraints and domain entities. The repository also has `tests/CoverageReport/` and performance scripts under `performance/`.

Run locally:

```bash
dotnet restore Qaryati.slnx
dotnet build Qaryati.slnx --configuration Release
dotnet test Qaryati.slnx --configuration Release
```

### GitHub Actions

The workflow at `.github/workflows/ci.yml`:

- Triggers on pushes and PRs involving `main` and `develop`, with manual dispatch support.
- Uses the .NET 10 SDK.
- Includes an auto-format job for non-PR events.
- Verifies formatting, performs a Release build and runs the test suite.

A successful MonsterASP **publish** confirms compilation and publishing, **not** that the entire CI test suite or production endpoint matrix passed.

## Production deployment: GitHub → MonsterASP → Neon

### Production topology

```text
Developer (Mac / Git)
        |
        v
GitHub: ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE
        |
        | Pull request + merge into main
        v
MonsterASP.NET FreeSite Git deployment
  - Repository subproject: Qaryati/
  - Build target: src/Qaryati.Api/Qaryati.csproj
  - .NET 10 publish
  - IIS/ASP.NET Core hosting
        |
        | Npgsql, configured connection string
        v
Neon hosted PostgreSQL
  - EF Core migrations and Identity tables
  - Villages and related domain data
  - BackgroundJobs and analytics views
```

### Known deployed site

| Item | Value / state |
|---|---|
| Provider | MonsterASP.NET |
| Plan | FreeSite |
| Domain | `besho122.runasp.net` |
| Site ID (observed in publish path) | `site115289` |
| Repository | `ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE` |
| Deployment branch | `main` |
| Build project | `Qaryati/src/Qaryati.Api/Qaryati.csproj` |
| Published assembly | `Qaryati.dll` |
| Production database | Neon PostgreSQL |
| Verified endpoint | `GET http://besho122.runasp.net/api/v1/villages` → `200` |
| Swagger | HTTP `/swagger/v1/swagger.json` → `404` at last test |
| HTTPS | TLS connection reset at last test |

### Deployment steps

**1. Develop and test locally**

```bash
cd Qaryati
dotnet build Qaryati.slnx
dotnet test Qaryati.slnx
```

**2. Create a feature branch**

`main` has repository rules requiring pull requests; direct `git push origin main` was rejected with `GH013`.

```bash
git switch main
git pull origin main
git switch -c fix/example-change
# Edit your files
git add .
git commit -m "fix: describe the change"
git push -u origin fix/example-change
```

Open a PR into `main`, resolve checks/reviews and merge. The remote URL should be the organization repository:

```bash
git remote set-url origin https://github.com/ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE.git
```

**3. Configure MonsterASP**

In the MonsterASP dashboard, configure the repository, deployment branch, subproject path and build project. Add runtime environment variables for the Neon connection string and JWT. Optionally configure admin seeding, Google Maps and Swagger.

**4. Deploy**

After merging, run **Pull latest → Build & publish** in MonsterASP. Confirm the build corresponds to the intended `main` commit.

**5. Check the publish log**

A successful December 7, 2026 deployment included:

```text
Qaryati -> D:\Deploy\site115289\publish\
Publish OK. Promoting to site (app_offline + copy)...
Promote completed.
```

This is evidence of build/promotion success, but not a substitute for live HTTP checks.

**6. Verify the runtime**

```bash
curl -i --max-time 15 http://besho122.runasp.net/api/v1/villages
curl -i --max-time 15 http://besho122.runasp.net/swagger/v1/swagger.json
curl -Iv --connect-timeout 10 --max-time 20 https://besho122.runasp.net/
```

Avoid sending credentials to any HTTP URL. After HTTPS is fixed, repeat all checks with `https://`.

## Deployment verification and troubleshooting

### Verified success: API/database

The live `GET /api/v1/villages` request returned `200 OK` with JSON containing pagination information and village records. The response showed `totalCount: 18` at that time.

Previous production logs also showed successful EF Core commands querying Identity roles and updating/selecting `BackgroundJobs`. This demonstrates actual PostgreSQL connectivity and a functioning background job polling path.

### Swagger returns `404`

**Observed:** `GET http://besho122.runasp.net/swagger/v1/swagger.json` returned `404 Not Found` after a successful publish.

Check, in order:

1. Does the deployed `main` commit contain the Swagger condition in `Program.cs`?
2. Is `Swagger__Enabled=true` present in the *running site's* MonsterASP environment variables?
3. Were settings saved and the application restarted/re-published?
4. Is the request reaching the correct website and default Swagger route?
5. Do server logs indicate a startup or middleware/configuration problem?

A working `GET /api/v1/villages` with a failing Swagger path strongly suggests a documentation-configuration/deployment issue, not a general API/database outage.

### HTTPS/TLS connection reset

**Observed on Mac:** DNS resolved the site to `46.4.165.213`, TCP connected to port 443, but the server or intermediate network device reset the connection during TLS ClientHello:

```text
LibreSSL: Connection reset by peer
curl: (35) Recv failure: Connection reset by peer
```

Meanwhile port 80 produced normal HTTP responses, including `200` from the API.

This is an **HTTPS endpoint / TLS / binding / hosting** issue, not a typical controller exception. Verify the MonsterASP HTTPS/SSL state and binding and contact hosting support if FreeSite certificate activation is required. Do not assert it was fixed until `curl -Iv https://...` succeeds.

### `404` at `/`

Qaryati is a Web API and does not necessarily define `GET /`. A `404` at the root is not sufficient evidence that the API is down. Query an actual controller route.

### `BackgroundJobs` missing

**Previously observed:** the worker failed because the corresponding PostgreSQL table was absent, even though an empty migration marker had been recorded.

**Resolved in observed session:** the real `AddBackgroundJobs` migration was applied, table existence was verified, and SQL polling commands succeeded. For any new environment, use migration listing and `to_regclass()` to verify independently.

### Identity seeding warning

```text
SeedAdmin settings not configured; skipping admin seed.
```

Expected if optional seed settings are absent. It does not imply a failed EF Core connection. Configure only when you intentionally need an initial admin account.

### Data Protection ephemeral keys warning

The host logged in-memory/ephemeral ASP.NET Core Data Protection keys. Restarting the app may invalidate any protected state dependent on those keys. Configure persistent, access-controlled key storage for production use if applicable. Treat this separately from JWT signature configuration.

### HTTPS redirection warning

```text
Failed to determine the https port for redirect.
```

This can arise when ASP.NET Core cannot infer the HTTPS port behind the host/proxy. Verify correct hosting forwarding and HTTPS configuration before changing middleware. The warning alone does not prove the root cause of the external TLS reset.

### Verbose EF SQL logs

The hosted worker polls repeatedly and may generate substantial informational logs. Consider production-specific EF Core logging levels and job polling frequency after functionality has been validated.

## Security and operational considerations

- **Credentials:** Keep Neon credentials, JWT signing keys, Google Maps keys and admin passwords out of Git and public documentation. Rotate any previously disclosed secrets before broader access.
- **TLS:** Do not use live authentication, authorization or secret-bearing requests until HTTPS works.
- **Least privilege:** Protect write and administrative endpoints with authorization and narrow database permissions.
- **Swagger in production:** Set `Swagger__Enabled=true` only deliberately. Swagger provides an inventory of available operations and is generally publicly readable unless access controls are added.
- **Database changes:** Back up Neon, inspect migration scripts and never arbitrarily delete production tables or history rows.
- **Identity:** Use strong initial admin credentials, and restrict access to production seeding settings.
- **Data Protection:** Persist and protect Data Protection keys if the deployed application relies on protected state surviving restarts.
- **Storage:** Review how uploaded village images are stored on the hosting filesystem; ordinary deployment promotions and app restarts should not be assumed to provide durable object storage.
- **Background work:** Monitor resource usage, PostgreSQL query load, expired leases, retries and execution failures on the free hosting plan.
- **Third-party integrations:** Protect Google Maps credentials and set appropriate API restrictions/quotas.
- **API consumers:** Use versioned routes, pagination, status codes and DTO contracts; avoid depending on incidental database field layout.

## Development workflow

1. **Create a feature branch** from current `main`.
2. **Implement changes** in the appropriate layer (domain, contracts, application, infrastructure, API).
3. **Add or update tests**, including request/response contracts and error cases.
4. **Add EF Core migrations** for schema changes; inspect generated files.
5. **Run format/build/test** locally.
6. **Create a GitHub PR** and satisfy branch-protection rules.
7. **Merge into `main`** after review.
8. **Deploy via MonsterASP Git integration** and confirm the published revision.
9. **Verify live endpoints and logs**; use Neon SQL Editor when database verification is needed.

Quick Git checks:

```bash
git status
git branch -a
git remote -v
git fetch origin
git log --oneline -5
```

To compare what your branch changes relative to `main`:

```bash
git diff origin/main...HEAD
```

## Current status and next steps

**Observed as of December 7, 2026:**

| Item | Status | Evidence / note |
|---|---|---|
| .NET 10 app build/publish | ✅ Confirmed | MonsterASP publish log: `Publish OK`, `Promote completed` |
| Application route | ✅ Confirmed | `GET /api/v1/villages` returned `200` |
| Neon PostgreSQL connectivity | ✅ Confirmed | Live village data and successful EF Core commands |
| `BackgroundJobs` table | ✅ Confirmed | Neon `to_regclass()` and successful SQL worker commands |
| Background polling | ✅ Confirmed | Successful queries in provided worker logs |
| Pull-request workflow | ✅ Confirmed | Direct push to `main` rejected with GH013 |
| Swagger in Production | ⚠️ Not yet verified working | HTTP OpenAPI JSON returned `404` |
| HTTPS on custom subdomain | ❌ Not working at last test | TLS reset during handshake |
| Initial admin seeding | ⚠️ Optional/unconfigured in observed logs | Seeder warning |
| Durable Data Protection key storage | ⚠️ Needs configuration/review | Ephemeral repository warnings |
| Full production integration test suite | ❓ Not verified | Build success and one live API route are insufficient |

**Prioritized remaining work:**

1. **Resolve MonsterASP HTTPS/TLS** and test `https://besho122.runasp.net/api/v1/villages`.
2. **Verify Swagger configuration at runtime**, enable deliberately, and confirm `/swagger/v1/swagger.json` returns `200`.
3. **Import OpenAPI into Apidog**, using HTTPS and private variables for tokens.
4. **Rotate previously exposed credentials** and confirm database/host configuration contains no accidental leaked values.
5. **Review production hardening:** Data Protection key storage, logging, upload storage, background-worker load and secure admin onboarding.
6. **Exercise representative read/write/auth/analytics/import cases**, with test data only and appropriate backups.

---


---

## Detailed API reference

This section documents routes confirmed in the corresponding controller source files. The application-wide prefix is `/api/v1`, and IDs marked `int` or `guid` have ASP.NET Core route constraints. Authorization behavior is documented where the controller explicitly declares an authorization attribute; **absence of an attribute is a code-review finding, not a recommendation to expose the operation publicly**. The tables describe routing, not all accepted query/body fields, which remain defined by DTOs and validators.

### Village catalog

| Verb | Route | Operation | Controller-level access |
|---|---|---|---|
| GET | `/api/v1/villages` | Query/list villages | No explicit authorization attribute |
| GET | `/api/v1/villages/{id:int}` | Read a village | No explicit authorization attribute |
| POST | `/api/v1/villages` | Create a village | `Admin`, `Editor` |
| DELETE | `/api/v1/villages/{id:int}` | Delete a village | `Admin` |
| GET | `/api/v1/villages/geo-search` | Geospatial village lookup | Check applicable policy |
| GET | `/api/v1/villages/{villageId:int}/recommendations` | Related/recommended villages | Check applicable policy |

`VillagesController` exposes the observed catalog methods above; do not assume there is an update route on that controller without checking the deployed OpenAPI contract. `VillageQueryRequest` provides the list query contract. The observed production response uses `items`, `page`, `pageSize`, `totalCount`, and `totalPages`.

### Village names, images, and locations

| Verb | Route | Operation |
|---|---|---|
| GET | `/api/v1/villages/{villageId:int}/names` | List village names |
| GET | `/api/v1/villages/{villageId:int}/names/{id:int}` | Retrieve a name |
| POST | `/api/v1/villages/{villageId:int}/names` | Add a name |
| PUT | `/api/v1/villages/{villageId:int}/names/{id:int}` | Update a name |
| DELETE | `/api/v1/villages/{villageId:int}/names/{id:int}` | Delete a name |
| GET | `/api/v1/villages/{villageId:int}/images` | List image metadata |
| GET | `/api/v1/villages/{villageId:int}/images/{id:int}` | Retrieve image metadata |
| POST | `/api/v1/villages/{villageId:int}/images` | Upload image using multipart form data |
| GET | `/api/v1/villages/{villageId:int}/images/{id:int}/file` | Read image binary |
| DELETE | `/api/v1/villages/{villageId:int}/images/{id:int}` | Delete image |
| GET | `/api/v1/villages/{villageId:int}/locations` | List geographic records |
| GET | `/api/v1/villages/{villageId:int}/locations/{id:int}` | Read location |
| POST | `/api/v1/villages/{villageId:int}/locations` | Create location |
| PUT | `/api/v1/villages/{villageId:int}/locations/{id:int}` | Update location |
| DELETE | `/api/v1/villages/{villageId:int}/locations/{id:int}` | Delete location |
| GET | `/api/v1/villages/{villageId:int}/locations/{locationId:int}/route` | Calculate route from query-supplied origin |

Image uploads require `multipart/form-data` with `file`, `title`, and optional `description`. The upload endpoint is implemented with `IFormFile`; image validation and persistence live below the controller. The location route endpoint validates a `CalculateVillageRouteRequest` containing origin latitude and longitude. The Google Routes integration may require an external API key and network access.

**Security review item:** The inspected name, image, location, population-record and information-source controllers do not declare `[Authorize]` on their write methods. Evaluate this against the intended API access model before exposing data modification to untrusted clients.

### Village relationships and graph theory

| Verb | Route | Operation / access |
|---|---|---|
| GET | `/api/v1/villages/{villageId:int}/relationships` | List relations; `[AllowAnonymous]` |
| GET | `/api/v1/villages/{villageId:int}/relationships/{id:int}` | Read relation; `[AllowAnonymous]` |
| POST | `/api/v1/villages/{villageId:int}/relationships` | Create relation; `Admin`, `Editor` |
| PUT | `/api/v1/villages/{villageId:int}/relationships/{id:int}` | Update relation; `Admin`, `Editor` |
| DELETE | `/api/v1/villages/{villageId:int}/relationships/{id:int}` | Remove relation; `Admin` |
| GET | `/api/v1/graph/villages/{villageId:int}/traversal` | Graph traversal |
| GET | `/api/v1/graph/villages/{sourceId:int}/shortest-path/{targetId:int}` | Shortest path in village graph |
| GET | `/api/v1/graph/components` | Component analysis |
| GET | `/api/v1/graph/cycle` | Directed cycle analysis |

Graph operations are distinct from real-world driving directions. A BFS shortest path over village relationships minimizes **number of graph edges** when edges are unweighted; it does not minimize road distance or travel time. The routing subsystem provides different cost/ordering mechanisms.

### Historical records, heritage, facilities, and economy

The following resource families share village-scoped CRUD patterns: list, detail, create, update, and delete. In each family the base URL ends with the named resource; detail/update/delete append `/{id:int}`.

| Resource | Base path | Read access declared | Create/update access | Delete access |
|---|---|---|---|---|
| Historical events | `/api/v1/villages/{villageId:int}/historical-events` | `AllowAnonymous` | `Admin`, `Editor` | `Admin` |
| Heritage sites | `/api/v1/villages/{villageId:int}/heritage-sites` | `AllowAnonymous` | `Admin`, `Editor` | `Admin` |
| Public facilities | `/api/v1/villages/{villageId:int}/facilities` | `AllowAnonymous` | `Admin`, `Editor` | `Admin` |
| Economic activities | `/api/v1/villages/{villageId:int}/economic-activities` | `AllowAnonymous` | `Admin`, `Editor` | `Admin` |

Additional analytical endpoints:

| Verb | Route | Purpose |
|---|---|---|
| GET | `/api/v1/villages/{villageId:int}/timeline` | Historical timeline |
| GET | `/api/v1/heritage/preservation-priorities` | Preservation priority scoring; `AllowAnonymous` |

The domain and contracts include sources, approximate dates, descriptions, heritage types, economic activity types, and facility types. Field-level validation is defined by application validators and DTOs rather than inferred from a generic REST convention.

### Population and demographic intelligence

| Verb | Route | Operation |
|---|---|---|
| GET | `/api/v1/villages/{villageId:int}/population-records` | Read population records |
| GET | `/api/v1/villages/{villageId:int}/population-records/{id:int}` | Read one record |
| POST | `/api/v1/villages/{villageId:int}/population-records` | Create record |
| PUT | `/api/v1/villages/{villageId:int}/population-records/{id:int}` | Update record |
| DELETE | `/api/v1/villages/{villageId:int}/population-records/{id:int}` | Delete record |
| GET | `/api/v1/population/analytics/villages/{villageId:int}` | Growth/analytics for village |
| GET | `/api/v1/population/analytics/compare` | Compare demographics |
| GET | `/api/v1/population/density/villages/{villageId:int}` | Density for village |
| GET | `/api/v1/population/density/compare` | Compare density |
| GET | `/api/v1/population/forecast/villages/{villageId:int}` | Population forecast |

Population is a time-indexed data domain. The repository contains both interval and annualized growth strategies and both linear-regression and exponential forecasting strategies. Forecast outputs should be interpreted as mathematical projections conditioned on data quality and model assumptions, **not official population estimates**. Density depends on the availability and compatibility of area data.

### Analytics, clustering, anomaly detection, and route optimization

| Verb | Route | Purpose |
|---|---|---|
| GET | `/api/v1/analytics/governorates/{id}/report` | Governorate report |
| POST | `/api/v1/analytics/governorates/{id}/report/jobs` | Queue report generation; authenticated |
| GET | `/api/v1/analytics/geographic-clusters` | Geographic clustering |
| GET | `/api/v1/analytics/geographic-anomalies` | Geographic anomaly detection |
| POST | `/api/v1/routes/optimize` | Optimize village order |

The governorate reporting migration creates two PostgreSQL **materialized views**, `governorate_analytics` and `governorate_facility_distribution`. Materialized views contain results from the last refresh rather than dynamically recalculating on every select. Ensure report refresh behavior and permissions are considered when interpreting results.

### Information sources, authentication, imports, and jobs

| Verb | Route | Description |
|---|---|---|
| GET | `/api/v1/informationsources` | List sources |
| GET | `/api/v1/informationsources/{id:int}` | Source detail |
| POST | `/api/v1/informationsources` | Create source |
| PUT | `/api/v1/informationsources/{id:int}` | Update source |
| DELETE | `/api/v1/informationsources/{id:int}` | Delete source |
| POST | `/api/v1/auth/register` | User registration |
| POST | `/api/v1/auth/login` | User login |
| POST | `/api/v1/auth/users/{userId:guid}/roles` | Assign role; `Admin` |
| GET | `/api/v1/auth/users/{userId:guid}/roles` | List roles; `Admin` |
| GET | `/api/v1/auth/users/{userId:guid}/roles/{role}` | Test role; `Admin` |
| PUT | `/api/v1/auth/users/{userId:guid}/roles` | Set roles; `Admin` |
| DELETE | `/api/v1/auth/users/{userId:guid}/roles/{role}` | Remove role; `Admin` |
| POST | `/api/v1/imports` | Immediate CSV/JSON import; `Admin`, `Editor` |
| POST | `/api/v1/imports/jobs` | Queue CSV/JSON import; `Admin`, `Editor` |
| GET | `/api/v1/jobs/{jobId:guid}` | Status of an owned job; authenticated |

**Source route detail:** Because `InformationSourcesController` uses `[Route("api/v1/[controller]")]`, its route token resolves to `informationsources` rather than the short `/sources` alias. ASP.NET Core's route matching is case-insensitive by default.

**Import contract:** The inspected controller accepts a file and an `ImportType` form field, detects `.csv` or `.json`, rejects empty files, and imposes a maximum **20 MiB** import file size (plus a small multipart request allowance). Invalid import types or extensions are rejected. The background-import endpoint requires an `Idempotency-Key` HTTP header; if accepted, it returns `202 Accepted` with a status URL. Idempotency is enforced by the job service and database uniqueness constraints, not by the HTTP client alone.

### API response semantics and errors

| Code | Meaning in this API context |
|---|---|
| `200 OK` | Successful read, update, or synchronous processing |
| `201 Created` | A newly created resource or registration |
| `202 Accepted` | Asynchronous work was accepted, not necessarily completed |
| `204 No Content` | Successful deletion or role mutation |
| `400 Bad Request` | Input failed request/validation constraints |
| `401 Unauthorized` | Authentication absent or invalid where required |
| `403 Forbidden` | Authenticated principal lacks a required role/policy |
| `404 Not Found` | Route or target entity not found; context determines which |
| `409 Conflict` | Domain uniqueness/state conflict where handled |
| `500` | Unhandled server failure; inspect correlation and logs |

The application registers `GlobalExceptionHandler` and `AddProblemDetails()`, but some controllers return their own JSON error objects. Consumers should handle documented HTTP status codes and not assume every error payload has one identical shape.

---

## Domain model and data ownership

The domain assembly provides model classes such as `Village`, `VillageName`, `VillageImage`, `VillageLocation`, `VillageRelationship`, `HistoricalEvent`, `HeritageSite`, `CulturalCharacteristic`, `PopulationRecord`, `PublicFacility`, `EconomicActivity`, `InformationSource`, `AuditRecord`, and `BackgroundJob`.

### Logical relationships

```mermaid
flowchart LR
    V[Village] --> N[VillageName]
    V --> I[VillageImage]
    V --> L[VillageLocation]
    V --> P[PopulationRecord]
    V --> H[HistoricalEvent]
    V --> S[HeritageSite]
    V --> F[PublicFacility]
    V --> E[EconomicActivity]
    V --> R[VillageRelationship]
    R --> V2[Related Village]
    SRC[InformationSource] -.-> P
    SRC -.-> H
    SRC -.-> N
    U[Identity User] --> J[BackgroundJob]
```

This is a **conceptual relationship diagram**, not a generated physical entity-relationship diagram. Actual nullability, foreign keys, deletion behavior, and unique constraints should be taken from `QaryatiDbContext` and the migrations. A background job's owner is represented by `OwnerId`; user access to job status is checked against the authenticated owner.

### Persistence principles

1. Application services depend on repository interfaces instead of constructing concrete EF Core contexts.
2. Infrastructure owns provider-specific details such as `UseNpgsql`, entity mappings, SQL views and file storage.
3. Request/response DTOs form a boundary between external clients and internal entities.
4. Database constraints complement, but do not replace, application validation.
5. Any multi-step write that must be atomic should be assessed for an appropriate transaction boundary.
6. Deleting a village can affect dependent data; review configured cascade/restrict behavior before bulk deletion.

### Relevant database objects

| Object | Purpose | Evidence |
|---|---|---|
| `Villages` | Primary village catalog | Live query and EF domain |
| `AspNetRoles` | Identity role lookup | Observed startup SQL |
| `BackgroundJobs` | Persistent queued-work state | Verified SQL and 2026-12-04 migration |
| `__EFMigrationsHistory` | Applied EF migrations | Queried during repair |
| `governorate_analytics` | Governorate materialized aggregate | 2026-12-02 migration |
| `governorate_facility_distribution` | Facility composition by governorate | 2026-12-02 migration |

Domain table names for other entities should be confirmed against EF Core mappings rather than assumed to match C# class names in all cases.

### The background-job migration incident (December 2026)

The team encountered a classic migration drift scenario:

1. An empty, locally generated migration named `20261207170635_AddBackgroundJobs` was applied to Neon and added to migration history but did **not** create the table.
2. Pulling the team's latest source revealed the authentic `20261204105727_AddBackgroundJobs` migration, which contained `CreateTable("BackgroundJobs")`, indexes, attempt/progress constraints and lease columns.
3. Two classes called `AddBackgroundJobs` caused compiler collisions until the empty migration's class was renamed.
4. The correct earlier migration was applied after reviewing the state; Neon began returning a non-null relation for `BackgroundJobs`.
5. Production worker logs subsequently showed successful updates and `FOR UPDATE SKIP LOCKED` queries.

**Lessons:** A migration being in `__EFMigrationsHistory` is not proof that the intended schema exists. Compare the actual database schema with the migration's `Up()` implementation. Never rewrite applied migrations casually, delete production history rows, or rely only on `has-pending-model-changes` when merging branches with disjoint migration histories.

### Recommended migration lifecycle

```bash
# Run from Qaryati/
dotnet ef migrations list \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api

# Inspect provider-generated SQL for the target environment
dotnet ef migrations script --idempotent \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api \
  --output migrations-review.sql
```

Review `migrations-review.sql`, take a Neon restore point or backup, and verify the **actual connection target** before executing `dotnet ef database update`. The repository's development connection settings and production connection string must not be mixed inadvertently.

Useful PostgreSQL read-only queries:

```sql
SELECT current_database(), current_schema(), current_user;

SELECT "MigrationId"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";

SELECT to_regclass('public."BackgroundJobs"') AS background_jobs_relation;

SELECT schemaname, matviewname
FROM pg_matviews
WHERE matviewname IN (
  'governorate_analytics',
  'governorate_facility_distribution'
);
```

---

## Technical design notes and algorithmic assumptions

### Graph processing

The graph module contains named BFS traversal, DFS traversal, BFS shortest-path, directed cycle, weakly connected component and strongly connected component strategies. Their suitability depends on whether relationships are modeled as directed edges and whether the operation treats the graph as directed or undirected. BFS yields minimum-hop paths on unweighted graphs; a cost-weighted road problem requires a different objective function.

### Route optimization

The project registers `NearestNeighborRouteStrategy` and `TwoOptRouteStrategy`. Nearest neighbor produces a rapid heuristic ordering; 2-opt improves an ordering through edge-reversal transformations. **Neither method guarantees a global optimum** in a general traveling-salesperson instance. Cost selection is abstracted through route-cost providers and may use straight-line or external driving data. When calling Google Routes, consider rate limits, provider latency, API-key validity and behavior when locations cannot be routed.

### Geographic clustering

`KMeansClusteringStrategy` and `DbscanClusteringStrategy` address different grouping assumptions: K-means requires an intended cluster count and tends to represent compact centroid-based groups; DBSCAN groups dense regions and can identify noise. Coordinate systems, distance scale, sparsity and parameter choice can materially change results. The repository also includes invalid-coordinate, duplicate-coordinate, isolated-village and statistical-outlier anomaly strategies; these are complementary checks rather than interchangeable definitions of anomaly.

### Population modelling

Population analysis supports interval and annualized growth; forecasting includes linear regression and exponential methods. A useful mathematical interpretation is:

- **Annualized growth:** compound rate inferred from two population observations over a positive number of years.
- **Linear regression:** approximate trend with an affine function of year.
- **Exponential growth:** approximate trend with multiplicative rate change.
- **Density:** population divided by valid area data for the associated period.

A population time series may be incomplete, irregular or non-monotonic. Negative or zero population, duplicate reference years, invalid area or very few observations require explicit validation and careful interpretation of results. The implemented formulas and validators—not these conceptual descriptions—are authoritative for exact outputs.

### Heritage prioritization

The codebase includes a weighted scoring engine and sensitivity analyzer. Weighted scores are decision-support mechanisms whose outputs depend on criteria, weights, normalization and available source evidence. Sensitivity analysis tests how rankings may shift when weights vary; the result should not be treated as an objective heritage designation.

### Historical timeline

`DecadeTimelineStrategy` and `GapTimelineStrategy` support two different ways to view time-based events. Incomplete and approximate dates are meaningful in historical datasets; the `HistoricalEvent` model includes approximate-date handling. Data provenance is important when presenting or ranking historical records.

---

## Background-job processing: operational reference

### Logical queue lifecycle

```mermaid
flowchart TD
    A[Authenticated request] --> B[Validate request and idempotency key]
    B --> C[Persist job in PostgreSQL]
    C --> D[Return 202 Accepted and status URL]
    D --> E[Hosted worker polls eligible jobs]
    E --> F[Claim job using row lock and lease]
    F --> G[Execute registered handler]
    G --> H{Succeeded?}
    H -->|Yes| I[Persist progress, result and completion]
    H -->|No| J{Retry allowed?}
    J -->|Yes| K[Set next-attempt time]
    K --> E
    J -->|No| L[Persist terminal failure]
```

### Job persistence details

The observed `BackgroundJobs` migration defines:

- `Id` (UUID), `Type`, `Status` and `OwnerId`.
- `IdempotencyKey` and `RequestHash` to detect/reject incompatible duplicate submissions.
- `Payload` and optional binary `FileContent` for queued import data.
- `Result`, `Progress`, `ErrorMessage` and retry counters.
- Creation, update, schedule, start, completion and lease timestamps.
- Optional `LeaseToken` for claimed work.
- Check constraints on retry counters and progress range.
- Indexes on `(OwnerId, IdempotencyKey)`, status/lease expiration and status/next-attempt scheduling.

The uniqueness constraint on `(OwnerId, IdempotencyKey)` avoids a second equivalent submission being silently inserted for the same owner/key combination; the request hash provides extra payload consistency information. This does not make arbitrary external side effects automatically exactly-once: handler idempotency and failure recovery are still important.

### Operational considerations

- The worker is registered via `AddHostedService<BackgroundJobWorker>()` in the inspected code.
- Polling continues even when the queue is empty and can generate frequent successful database commands.
- Application restarts may interrupt in-flight work; lease expiry and retries are intended to aid recovery.
- A `202` response signals durable submission, not guaranteed final success; clients must poll the job-status route.
- Job status is owner-scoped; access checks should not leak other users' jobs.
- Large uploaded files may affect both request memory usage and database `bytea` storage.
- Hosts with process-suspension or idle-shutdown behavior are not a substitute for always-on dedicated worker hosting; deployment suitability should be tested under actual hosting limits.

### Example non-sensitive job diagnostics

```sql
SELECT "Status", COUNT(*) AS job_count
FROM "BackgroundJobs"
GROUP BY "Status"
ORDER BY "Status";

SELECT "Id", "Status", "AttemptCount", "MaxAttempts",
       "CreatedAtUtc", "UpdatedAtUtc", "NextAttemptAtUtc"
FROM "BackgroundJobs"
ORDER BY "CreatedAtUtc" DESC
LIMIT 20;
```

Avoid exporting job payloads or uploaded file bytes into ordinary diagnostic logs.

---

## Local development playbook

### Clone and inspect

```bash
git clone https://github.com/ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE.git
cd ADVANCED-SOFTWARE/Qaryati

dotnet --version
dotnet restore Qaryati.slnx
dotnet build Qaryati.slnx --configuration Debug
```

The solution currently targets **.NET 10**. Use an SDK capable of building the `net10.0` projects and install `dotnet-ef` if you plan to manage EF migrations. The `Qaryati.Api` assembly is published as `Qaryati.dll`, even though the project file is `Qaryati.csproj`.

### Developer secrets

Configure `ConnectionStrings:QaryatiDatabase` and `Jwt:Key` with local User Secrets or a process environment variable. On macOS, a minimal user-secrets setup is:

```bash
dotnet user-secrets set "ConnectionStrings:QaryatiDatabase" \
  "Host=localhost;Port=5432;Database=qaryati;Username=qaryati;Password=REPLACE_WITH_LOCAL_PASSWORD" \
  --project src/Qaryati.Api

dotnet user-secrets set "Jwt:Key" \
  "REPLACE_WITH_A_LONG_RANDOM_DEVELOPMENT_SIGNING_KEY" \
  --project src/Qaryati.Api
```

These are **examples**, not real credentials. `UserSecretsId` exists in the API project. Never use a production Neon credential in a publicly shared shell history or README. Avoid placing secrets inside committed `appsettings.json`.

### Run and test locally

```bash
ASPNETCORE_ENVIRONMENT=Development \
  dotnet run --project src/Qaryati.Api --launch-profile http

# In another terminal:
curl -i http://localhost:5107/api/v1/villages
open http://localhost:5107/swagger
```

The checked launch profile specifies port **5107** for HTTP and **7111** for HTTPS. Explicitly set environment variables if your shell or IDE overrides launch settings. A successful local launch does not guarantee external map functionality or correct production credentials.

### Docker development without Neon

```bash
cp .env.example .env
# Set strong LOCAL values for POSTGRES_PASSWORD and Jwt__Key

docker compose up -d db

dotnet ef migrations script --idempotent \
  --project src/Qaryati.Infrastructure \
  --startup-project src/Qaryati.Api \
  --output migrations-local.sql

docker exec -i qaryati-db psql -v ON_ERROR_STOP=1 \
  -U qaryati -d qaryati < migrations-local.sql

docker compose up -d --build api
curl -i http://localhost:8080/api/v1/villages
```

Run the migration script only after the container's PostgreSQL healthcheck passes. The local compose file binds database port 5432 to `127.0.0.1`, maps API port 8080, and uses a named PostgreSQL volume. `docker compose down` does not delete the volume, whereas `docker compose down -v` does. **The Docker environment is a local development database, not the production Neon instance.**

### Developer commands by purpose

| Task | Command |
|---|---|
| Format verification | `dotnet format Qaryati.slnx --verify-no-changes` |
| Release build | `dotnet build Qaryati.slnx -c Release` |
| All tests | `dotnet test Qaryati.slnx -c Release` |
| List migrations | `dotnet ef migrations list --project src/Qaryati.Infrastructure --startup-project src/Qaryati.Api` |
| Create migration | `dotnet ef migrations add MeaningfulName --project src/Qaryati.Infrastructure --startup-project src/Qaryati.Api` |
| Run API | `dotnet run --project src/Qaryati.Api --launch-profile http` |
| Docker status | `docker compose ps` |
| API container logs | `docker compose logs --tail=100 api` |
| Commit check | `git status --short` |
| Compare with upstream | `git diff origin/main...HEAD` |

Migration commands connect to whichever database the startup project resolves; double-check the effective configuration **before** creating or applying migration changes.

---

## Testing strategy and quality gates

### Test layers

| Test project | Primary responsibility | Representative inspected test filenames |
|---|---|---|
| `Qaryati.Domain.UnitTests` | Domain entities, validators, enums, invariants | `VillageTests`, `SlugValidatorTests`, `VillageRelationshipTests` |
| `Qaryati.Application.UnitTests` | Service behavior, algorithm strategies, validation, imports | `VillageServiceTests`, `ImportServiceTests`, `PopulationForecastTests`, `HeritagePriorityScoringEngineTests` |
| `Qaryati.Infrastructure.IntegrationTests` | Data access, external-adapter logic and persistence assumptions | `MigrationTests`, `IdentityPersistenceTests`, `GoogleRoutesServiceTests` |
| `Qaryati.Api.IntegrationTests` | HTTP contracts, auth flows, controller behavior and exception handling | `VillagesCrudTests`, `AuthFlowTests`, `ProblemDetailsContractTests` |
| `Qaryati.ArchitectureTests` | Architectural boundaries and naming conventions | `ArchitectureTests`, `ApplicationLayerRulesTests`, `NamingConventionTests` |

The repository contains more tests than the examples shown here, including geographic search, village graph, image storage, analytics, public facilities, historical events, population records, imports and API error handling. **A test file's presence does not prove it passed in the latest CI run.**

### Suggested pre-merge verification

```bash
dotnet restore Qaryati.slnx
dotnet format Qaryati.slnx --verify-no-changes --no-restore
dotnet build Qaryati.slnx -c Release --no-restore
dotnet test Qaryati.slnx -c Release --no-build --no-restore
```

GitHub Actions defines format, build and test jobs for `main`/`develop` related events. The workflow's formatter job may commit changes on non-PR events; contributors should review CI-generated formatting commits when preparing a PR.

### Performance evidence and caveats

The repository includes `performance/read-heavy.js`, `performance/search-pagination.js`, `performance/authenticated-write.js`, plus result markdown files. Those are test **artifacts and scenarios**, not automatically current production capacity guarantees. Performance evaluation should record dataset size, hosting tier, concurrency, failure rate, p50/p95 latency, warm-up strategy, and external service effects. FreeSite behavior may differ substantially from local Docker runs.

---

## Production deployment handbook

### Deployment architecture

```mermaid
flowchart TD
    DEV[Developer on macOS] -->|Branch and pull request| GH[GitHub organization repository]
    GH -->|Merge into protected main| MAIN[main branch]
    MAIN -->|Git deploy| HOST[MonsterASP FreeSite / ASP.NET Core 10]
    HOST -->|Npgsql, TLS database connection| DB[(Neon PostgreSQL)]
    HOST -->|Optional route requests| MAPS[Google Routes API]
    CLIENT[Apidog / browser / curl] -->|API requests| HOST
    HOST -->|Background-job polling| DB
```

### Hosting configuration

| Item | Verified or configured value |
|---|---|
| Repository | `ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE` |
| Branch | `main`, pull-request protected |
| Subdirectory | `Qaryati/` |
| API build target | `Qaryati/src/Qaryati.Api/Qaryati.csproj` |
| Target framework | `net10.0` |
| Publish output | `D:\\Deploy\\site115289\\publish\\` in observed logs |
| Host | MonsterASP.NET FreeSite |
| Public site | `besho122.runasp.net` |
| Database provider | Neon PostgreSQL |
| Provider integration | EF Core Npgsql |
| Observed working endpoint | `GET http://besho122.runasp.net/api/v1/villages` |
| Swagger status at last verification | HTTP `404` |
| HTTPS status at last verification | TLS ClientHello connection reset |

### Runtime configuration reference

Use MonsterASP environment variables to configure runtime secrets without placing them in source control.

| Environment variable | Required? | Purpose |
|---|---|---|
| `ConnectionStrings__QaryatiDatabase` | Yes | Npgsql connection string to the intended PostgreSQL database |
| `Jwt__Key` | Required for configured JWT signing | Strong, private JWT signing key |
| `Jwt__Issuer` | Optional override | Issuer; base settings use `Qaryati` |
| `Jwt__Audience` | Optional override | Audience; base settings use `QaryatiClients` |
| `Jwt__ExpirationMinutes` | Optional override | Token lifetime; base settings use `60` |
| `SeedAdmin__Email` | Optional | Initial administrative account email |
| `SeedAdmin__Password` | Optional | Initial administrative account password |
| `GoogleMaps__ApiKey` | Conditional | Google Routes integration credential |
| `Swagger__Enabled` | Optional | Enable Swagger outside Development after deployed code supports the flag |
| `ASPNETCORE_ENVIRONMENT` | Hosting dependent | Production environment for public deployment |
| `Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command` | Optional | Reduce routine EF SQL log verbosity |

Configuration keys with `:` map to `__` in environment variables. `Swagger__Enabled=true` changes behavior only if the deployed `Program.cs` includes the conditional configuration check. **`BackgroundJobs__WorkerEnabled` is not supported as an off switch by the inspected unconditional worker registration**; don't document or use it as if it already exists.

### Neon connection template

```text
Host=YOUR_NEON_HOST;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require
```

Use connection details supplied by the Neon dashboard and the settings appropriate to its current endpoint type. Never publish a connection URL or actual password, including in screenshots, repository issues, CI logs, or a sample `.env` file.

### Deployment phases

1. Merge reviewed and tested code into `main` through a PR.
2. Verify MonsterASP's configured repository and target branch match the organization repo.
3. Configure environment variables for the host **before** starting the application.
4. Review new schema changes; apply migrations to Neon in a controlled, backed-up step.
5. Run MonsterASP **Pull latest → Build & publish**.
6. Confirm `Publish OK` and `Promote completed` in logs.
7. Read startup logs for seeding, connection failures and background-job exceptions.
8. Test a known controller endpoint, not only the root path.
9. Verify Swagger JSON and HTTPS as **separate checks**.
10. For API clients, enable the HTTPS base URL only after TLS succeeds.

### Known successful publish event

On December 7, 2026, MonsterASP logged successful restore/build for Domain, Contracts, Application, Infrastructure and API, followed by successful publication and promotion. Build artifacts were removed from the staging workspace after deployment. That cleanup is normal and **does not imply source files or production data were deleted**.

### Exact public test sequence

```bash
# 1. DNS and plain HTTP connectivity
dig +short besho122.runasp.net
curl -i --max-time 15 http://besho122.runasp.net/api/v1/villages

# 2. Swagger exposure (may return 404 until configured)
curl -i --max-time 15 http://besho122.runasp.net/swagger/v1/swagger.json

# 3. HTTPS TLS diagnostics (no credentials sent)
curl -Iv --connect-timeout 10 --max-time 20 \
  https://besho122.runasp.net/

# 4. After HTTPS is confirmed healthy
curl -i --max-time 15 https://besho122.runasp.net/api/v1/villages
```

### Deployment acceptance checklist

- [ ] Intended `main` revision is deployed.
- [ ] MonsterASP build/publish logs contain no compilation errors.
- [ ] The app starts and stays available through repeated requests.
- [ ] Neon connection resolves to the correct production database.
- [ ] EF migrations match actual schema.
- [ ] Identity role checks succeed.
- [ ] `BackgroundJobs` exists and worker does not repeatedly error.
- [ ] Public read endpoint returns expected JSON and pagination shape.
- [ ] Authentication and role checks pass over HTTPS.
- [ ] Swagger JSON loads as valid OpenAPI, if production documentation is enabled.
- [ ] HTTPS certificate and TLS handshake are working.
- [ ] Deployment has been assessed for restart persistence and upload storage.
- [ ] Sensitive runtime values are not in Git, README, logs, or shared Apidog collections.

---

## Security audit checklist and known review areas

### Security boundaries

The solution has Identity/JWT plumbing and role-based authorization in several controllers, but a complete security assessment must examine **every public write endpoint**, not only the central `AuthController`. Inspected write endpoints for population records, village names, village images, village locations and information sources do not declare `[Authorize]` attributes. Unless a global authorization policy exists elsewhere, they may be callable anonymously. The inspected `Program.cs` does not configure a global fallback policy. This should be reviewed and fixed before inviting external users to mutate production data.

### Recommended prioritized hardening

| Priority | Area | Action |
|---|---|---|
| Critical | HTTPS | Enable a valid certificate/binding and verify TLS on port 443 |
| Critical | Secrets | Rotate any previously exposed Neon, JWT or admin secrets |
| High | Write authorization | Enforce explicit roles or global authorization policy on all modifying routes |
| High | Admin bootstrap | Restrict seed admin credentials and review admin existence |
| High | Upload persistence | Ensure uploaded files persist across deployment, restart and scaling |
| High | Swagger exposure | Deliberately enable only when needed, potentially restrict access |
| High | Database migrations | Backup/restore-point and review generated DDL before production upgrades |
| Medium | Data Protection | Persist and protect ASP.NET Core Data Protection keys if required |
| Medium | Worker capacity | Monitor queue latency, DB load, retries, hosting process lifetime |
| Medium | Request sizing | Check upload, body and concurrency limits across app and host |
| Medium | Logging | Avoid sensitive payloads and reduce excessive routine SQL logging |
| Medium | Rate limits | Consider abuse protection for login, public analytics and external API calls |

**Important:** Merely making Swagger work does not secure or validate the API. The `GET /api/v1/villages` success proves a public read path and database access; it does not prove confidentiality or authorization of write operations.

### Authentication and JWT design considerations

- Configure a long random signing key and store it in a secret-capable host configuration source.
- Match issuer and audience validation expectations with issued JWTs.
- Keep token expiration appropriate to the application's threat model.
- Avoid logging bearer tokens, password submissions and administrative data.
- Avoid performing registration or login over the currently failing HTTPS site or its HTTP fallback.
- Review whether account self-registration should be publicly available in production.
- Use dedicated read-only demo credentials where appropriate after HTTPS is ready.

### Data protection and hosting warnings

The observed MonsterASP startup logs reported ephemeral Data Protection keys and an HTTPS redirection-port warning. The former concerns ASP.NET Core protected state surviving restarts; the latter concerns application-side port detection behind hosting infrastructure. Neither log line alone establishes the cause of a broken external TLS handshake. The TLS failure occurred during ClientHello, before ASP.NET Core could process the request.

---

## Troubleshooting decision tree

```mermaid
flowchart TD
    A[Request does not work] --> B{DNS resolves?}
    B -->|No| C[Check DNS, typo and domain configuration]
    B -->|Yes| D{TCP connects?}
    D -->|No| E[Check host availability and port/binding]
    D -->|Yes| F{HTTPS handshake succeeds?}
    F -->|No| G[Review certificate, binding, TLS or intermediary reset]
    F -->|Yes| H{HTTP status?}
    H -->|404| I[Check exact route, Swagger flag and deployed revision]
    H -->|401 or 403| J[Check HTTPS, JWT and role permissions]
    H -->|500| K[Review application logs and DB configuration]
    H -->|200| L[Validate payload, pagination and data correctness]
```

### Symptom-to-action guide

| Symptom | Evidence to collect | Appropriate next check |
|---|---|---|
| GitHub `GH013` on `main` | Git push output | Create feature branch and PR; don't force-push |
| Duplicate EF migration class | C# compiler error | Compare same-named migrations and their migration IDs |
| Migration applied but table missing | `__EFMigrationsHistory` + `to_regclass()` | Inspect actual migration `Up()` operations |
| `BackgroundJobWorker` SQL exceptions | Full exception + SQL target | Check schema/migration and connection |
| Repeated successful worker SQL | EF log level/info | Normal polling; assess overhead rather than treating as failure |
| HTTP `404` on `/` | Actual controller routes | Test `/api/v1/villages` |
| HTTP `404` on Swagger JSON | `Program.cs`, env and deployed revision | Check Production flag and deployment |
| TLS ClientHello reset | `curl -Iv` | Review MonsterASP HTTPS/certificate/binding |
| Admin seed warning | Seed configuration | Optional seed disabled; expected when absent |
| Ephemeral Data Protection warning | Startup key repository log | Configure persistent protected key store if needed |
| Build succeeded but endpoint failed | Publish log + runtime logs | Distinguish compilation/publish from service availability |

---

## Project governance, contributing and release discipline

### Git branch management

The organization protects `main` through GitHub repository rules; the observed error was:

```text
GH013: Repository rule violations found for refs/heads/main
Changes must be made through a pull request.
```

A contributor should use the current organization remote:

```bash
git remote set-url origin \
  https://github.com/ADVANCED-SOFTWARE-122/ADVANCED-SOFTWARE.git

git fetch origin
git switch main
git pull --ff-only origin main
git switch -c docs/describe-work

# Make and verify the intended changes
git add README.md
git commit -m "docs: expand technical and deployment documentation"
git push -u origin docs/describe-work
```

Proposed pull requests should state purpose, impacted endpoints, schema changes, security considerations, test evidence and deployment/rollback notes. For changes to EF migrations, coordinate with team members before committing newly generated migrations so that two branches do not introduce inconsistent schema histories.

### Recommended PR description template

```markdown
## Summary
Explain the problem and implementation.

## Areas affected
- API routes / services / DTOs
- Persistence or migrations
- Authentication or authorization
- Deployment configuration

## Validation
- [ ] Build successful
- [ ] Relevant tests successful
- [ ] Migration SQL reviewed, if applicable
- [ ] No secrets committed
- [ ] Production rollout and rollback considered

## Evidence
Provide non-sensitive command output or CI links.
```

### Versioning and backward compatibility

The API prefix is currently `api/v1`. Breaking DTO, error-contract, filtering, pagination, or authentication behavior should be coordinated with API consumers. When possible, prefer additive changes or explicitly document compatibility implications before introducing a new version. A README alone is not a replacement for a published OpenAPI contract.

### Ownership and external services

- GitHub hosts source review and CI.
- MonsterASP hosts the running application and manages web bindings and deployment promotion.
- Neon hosts production PostgreSQL; it is **not** the same service as MonsterASP.
- Google Routes is an optional external integration with its own API key and quotas.
- Apidog consumes the deployed API or imported OpenAPI schema; it is not the API host.

### Documentation verification policy

- **Source-verified:** implementation details inspected in actual repository files.
- **Runtime-verified:** behavior observed in posted SQL, curl or MonsterASP logs.
- **Configured / intended:** instructions requiring further operator action.
- **Suggested improvement:** non-implemented security, monitoring or deployment recommendation.

No production uptime claim, test pass rate, exact service-level objective, vulnerability-free assurance, or live HTTPS/Swagger success is asserted without matching evidence.

---

## Notes on documentation accuracy

This README combines **verified repository source code** (solution, application startup, controllers, infrastructure configuration, Docker, CI, migrations) with **observed deployment results** from December 7, 2026. Live status can change; re-run the verification commands before describing a component as operational. Configuration values here are placeholders, not real credentials.

**Qaryati — قريتي** | ASP.NET Core 10 · PostgreSQL · EF Core · Neon · MonsterASP.NET · GitHub Actions
