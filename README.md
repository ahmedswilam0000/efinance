# StudentWebApp

A university records system for managing students, courses, instructors, and
enrollments, backed by SQL Server. The same functionality is exposed two
ways from one shared core: server-rendered Razor pages (`StudentApp.Web`)
for humans, and a versioned, JWT-secured JSON REST API (`StudentApp.Api`)
documented with Swagger, for programmatic access.

## Tech stack

- ASP.NET Core, .NET 10 (`net10.0`)
- Razor views (server-rendered MVC), custom CSS (no Bootstrap/JS framework)
- ADO.NET via `Microsoft.Data.SqlClient` (no ORM) against SQL Server
- `Asp.Versioning.Mvc` / `.ApiExplorer` — URL-segment API versioning (`/api/v1/...`)
- `Microsoft.AspNetCore.Authentication.JwtBearer` — JWT bearer authentication on the API
- `Serilog.AspNetCore` (+ Console and File sinks) — structured request/application logging on the API
- `Swashbuckle.AspNetCore` — Swagger UI, one document per API version, with a Bearer-token auth button

## Solution structure

The solution is split into five projects so the same business logic and
data access can be reused by both the API and the MVC app without duplicating
anything:

```
src/
  StudentApp.Domain           Entities + repository/UnitOfWork interfaces. No dependencies.
  StudentApp.Application       Business rules ("Services"). Depends only on Domain.
  StudentApp.Infrastructure    ADO.NET repositories + UnitOfWork (SQL Server). Depends on Domain.
  StudentApp.Api               ASP.NET Core Web API: versioning, JWT auth, Swagger, Serilog.
  StudentApp.Web                ASP.NET Core MVC: Razor views/controllers for humans.
```

`StudentApp.Api` and `StudentApp.Web` are two independent, separately-run
ASP.NET Core applications that both reference `StudentApp.Application` and
`StudentApp.Infrastructure` — they are two "renderers" (JSON vs HTML) sitting
on the same core, not two halves of one process.

## Architecture

Requests flow in one direction, top to bottom, in both apps:

```
StudentApp.Web Controllers (return Views)   ─┐
StudentApp.Api Controllers (return JSON)     ─┤─→ Application Services → IUnitOfWork → Infrastructure Repositories → SQL Server
```

- **`StudentApp.Domain`** — plain entity classes (`Student`, `Course`,
  `Instructor`, `Enrollment`) and the interfaces (`IStudentRepository`,
  `ICourseRepository`, `IInstructorRepository`, `IEnrollmentRepository`,
  `IUnitOfWork`) that the other layers depend on. Has no dependencies of its
  own, so nothing here can accidentally depend on ADO.NET or ASP.NET Core.
- **`StudentApp.Application`** — one `Service` class per entity
  (`StudentService`, `CourseService`, `InstructorService`,
  `EnrollmentService`) holding business rules that shouldn't live in a
  controller or a SQL query: "email must contain @", "credit hours must be >
  0", "can't enroll the same student in the same course twice", etc. Each
  service depends on `IUnitOfWork` (not a single repository), so it can
  coordinate multiple tables in one transaction — `EnrollmentService.Enroll`
  is the example: the "already enrolled?" check and the insert happen inside
  one transaction so they can't race. This layer also owns `SearchHelper`
  (see [Search](#search)), so both the API and the MVC app filter results
  identically.
- **`StudentApp.Infrastructure`** — `UnitOfWork` owns a single
  `SqlConnection` (opened in the constructor inside a try/catch/finally —
  if `Open()` throws, the `finally` block closes and disposes the
  connection instead of leaking a half-open one) and hands that same
  connection, plus the current `SqlTransaction` when one is open, to
  whichever repository is requested. The four `*Repository` classes are
  thin wrappers around raw `SqlCommand`/`SqlDataReader` calls — they never
  open their own connections, which is what makes the shared
  transaction/connection model possible.
- **`StudentApp.Api`** — `[ApiController]`s that call the *same* `Service`
  classes as the MVC app and return JSON. Adds API versioning, JWT
  authentication, Swagger, and Serilog on top (all detailed below).
- **`StudentApp.Web`** — thin MVC controllers that call a `Service` and
  render a `View`. No business logic is duplicated here versus the API.

Both apps register `IUnitOfWork` and all four `Service` classes as `Scoped`
in their own `Program.cs`.

## Prerequisites

- .NET 10 SDK
- SQL Server (the default connection string targets `localhost\SQLEXPRESS`
  with Windows auth — see below)

### Expected database schema

The app does not create the database — you need a SQL Server database named
`UniversityDB` (or update the connection string) with these tables:

| Table | Key columns |
|---|---|
| `Students` | `Student_Id`, `First_Name`, `Last_Name`, `Email`, `Enrollment_Year`, `Is_Deleted` |
| `Courses` | `Course_Id`, `Course_Name`, `Course_Code`, `Credit_Hours`, `Instructor_Id` (FK → Instructors) |
| `Instructors` | `Instructor_Id`, `First_Name`, `Last_Name`, `Email`, `Department` |
| `Student_Courses` | `Student_Course_Id`, `Student_Id` (FK), `Course_Id` (FK), `Enrollment_Date` |

Student writes (insert/update/delete) go through a stored procedure,
**`sp_ManipulateStudent`**, which must exist in the database. It's called
with:

- `@Action` = `'INSERT'` / `'UPDATE'` / `'DELETE'`
- `@First_Name`, `@Last_Name`, `@Email`, `@Enrollment_Year` (insert)
- `@Student_Id`, `@Enrollment_Year` (update)
- `@Student_Id`, `@HardDelete` (delete — soft-deletes by setting
  `Is_Deleted = 1` unless `@HardDelete = 1`)
- Output params: `@StatusCode` (`int`, `1` = success), `@StatusMessage`
  (`nvarchar(200)`)

This procedure's definition isn't in this repo — it must already exist on
the target SQL Server instance.

### Connection string

Both `StudentApp.Api/appsettings.json` and `StudentApp.Web/appsettings.json`
have their own copy:

```json
"ConnectionStrings": {
  "Default": "Server=localhost\\SQLEXPRESS;Database=UniversityDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Override per-environment via the matching `appsettings.Development.json` or
an environment variable (`ConnectionStrings__Default`) if your SQL Server
instance is named differently.

## Running the app

The API and the MVC app are separate ASP.NET Core projects — run each from
its own folder:

```bash
# Terminal 1 — Web API
cd src/StudentApp.Api
dotnet run

# Terminal 2 — MVC web app
cd src/StudentApp.Web
dotnet run
```

Default URLs (from each project's `Properties/launchSettings.json`):

| Project | HTTP | HTTPS |
|---|---|---|
| `StudentApp.Api` | `http://localhost:5284` | `https://localhost:7015` |
| `StudentApp.Web` | `http://localhost:5283` | `https://localhost:7014` |

The API's `launchUrl` is `swagger`, so `dotnet run` (or F5) opens Swagger UI
directly.

## Web UI (MVC pages)

| Route | Purpose |
|---|---|
| `/Students` | List active students (searchable), create, edit enrollment year, soft-delete |
| `/Courses` | List courses (searchable), create, edit (credit hours / instructor), delete |
| `/Instructors` | List instructors (searchable), create, edit department, delete |
| `/Enrollments` | List enrollments (searchable), enroll a student in a course, remove an enrollment |
| `/Home`, `/Home/Privacy` | Landing page (links to all four sections above) / privacy page |

A navigation bar (`Views/Shared/_Layout.cshtml`) links all four sections
from every page.

## Search

Every "list all" operation — on both the API and the MVC pages — accepts an
optional search term that matches **by id or by name**:

- If the term parses as an integer, it's matched exactly against the
  entity's id (`StudentId`, `CourseId`, `InstructorId`, `StudentCourseId`).
- Otherwise, it's matched as a case-insensitive substring against the
  entity's name field(s) — first/last/full name for Students and
  Instructors, course name/code for Courses, student name/course name for
  Enrollments.

This logic lives once, in `StudentApp.Application.Services.SearchHelper`,
and is used by every `Service.ListAll(...)`/`ListActiveStudents(...)`
method — so the API and the MVC search box can never drift out of sync.

- **API**: `GET /api/v1/{resource}?search=...` (e.g.
  `GET /api/v1/students?search=nour` or `?search=7`).
- **MVC**: a search box at the top of each Index page, submitted via `GET`
  so the term stays in the URL and the search box (shareable/bookmarkable
  links, browser back button works as expected).

## REST API, versioning, and Swagger

JSON endpoints are versioned in the URL (`Asp.Versioning.Mvc`) and live
under `/api/v{version}/...`. Currently there's one version, `1.0`; if
unspecified, requests are assumed to target `v1`.

| Resource | Endpoints |
|---|---|
| Auth | `POST /api/v1/auth/login` |
| Students | `GET /api/v1/students?search=`, `GET /api/v1/students/{id}`, `POST /api/v1/students` 🔒, `PUT /api/v1/students/{id}` 🔒, `DELETE /api/v1/students/{id}?permanently=false` 🔒 |
| Courses | `GET /api/v1/courses?search=`, `GET /api/v1/courses/{id}`, `POST /api/v1/courses` 🔒, `PUT /api/v1/courses/{id}` 🔒, `DELETE /api/v1/courses/{id}` 🔒 |
| Instructors | `GET /api/v1/instructors?search=`, `GET /api/v1/instructors/{id}`, `POST /api/v1/instructors` 🔒, `PUT /api/v1/instructors/{id}` 🔒, `DELETE /api/v1/instructors/{id}` 🔒 |
| Enrollments | `GET /api/v1/enrollments?search=`, `POST /api/v1/enrollments` 🔒, `DELETE /api/v1/enrollments/{studentCourseId}` 🔒 |

🔒 = requires a JWT bearer token (see below). All `GET` endpoints are public.

Adding a `v2` later means adding `[ApiVersion("2.0")]` to a controller (or a
new controller for just the changed endpoints) — `ConfigureSwaggerOptions`
(`Configuration/ConfigureSwaggerOptions.cs`) picks up new versions
automatically and gives each its own Swagger document.

Swagger UI is available at **`/swagger`** when running in the
`Development` environment, with a version dropdown and an **Authorize**
button for pasting in a bearer token. It's not enabled in Production.

## Authentication (JWT)

There's no `Users` table in the domain model, so authentication is a single
config-based demo admin account rather than a database-backed user store:

1. `POST /api/v1/auth/login` with `{ "username": "...", "password": "..." }`.
2. The API checks the credentials against `AdminCredentials` in
   `appsettings.json` (the password is compared as a SHA-256 hash — never
   stored in plaintext), using constant-time comparison to avoid timing
   attacks.
3. On success, it returns a signed JWT (`{ "token": "...", "expiresAtUtc":
   "..." }`) issued by `JwtTokenService` using the `Jwt` section of
   `appsettings.json` (issuer, audience, signing key, expiry).
4. Send that token as `Authorization: Bearer <token>` on any 🔒 endpoint
   listed above.

**Demo credentials** (change before any real deployment):
`admin` / `ChangeMe123!`

> ⚠️ The `Jwt:SigningKey` in `appsettings.json` is a placeholder. Before
> deploying anywhere real, replace it — and the admin password hash — and
> move both out of source control (user-secrets, environment variables, or
> a secret manager), since anyone who can read this repo can currently mint
> valid tokens.

## Logging (Serilog)

`StudentApp.Api` uses Serilog instead of the default `Microsoft.Extensions.Logging`
console logger, configured entirely from the `Serilog` section of
`appsettings.json`:

- **Console sink** — human-readable output while developing.
- **Rolling file sink** — `Logs/api-.log`, one file per day, 14 days
  retained (path is relative to the API's working directory; the `Logs/`
  folder is gitignored).
- `app.UseSerilogRequestLogging()` logs one structured line per HTTP
  request (method, path, status code, elapsed ms) in addition to whatever
  each action logs itself.

`StudentApp.Web` still uses the default ASP.NET Core logging providers —
Serilog was only asked for on the API.

## File-by-file guide

### `StudentApp.Domain`

- **`Entities/*.cs`** — `Student`, `Course`, `Instructor`, `Enrollment`:
  plain data classes mirroring the four DB tables, used as both the API's
  JSON shape and the MVC views' model.
- **`Interfaces/I*Repository.cs`, `IUnitOfWork.cs`** — the contracts that
  `Application` depends on and `Infrastructure` implements, so business
  logic never references ADO.NET directly.

### `StudentApp.Application`

- **`Services/StudentService.cs`, `CourseService.cs`,
  `InstructorService.cs`, `EnrollmentService.cs`** — validation and
  business rules, each depending on `IUnitOfWork`. Both the MVC and API
  controllers call into these same instances, so rules exist in exactly
  one place.
- **`Services/SearchHelper.cs`** — the shared id-or-name matching logic
  described under [Search](#search).

### `StudentApp.Infrastructure`

- **`Persistence/UnitOfWork.cs`** — owns one `SqlConnection` for the
  lifetime of a request, opened in the constructor with a
  try/catch/finally so a failed `Open()` still releases the connection;
  hands out the four repositories and manages `BeginTransaction`/
  `Commit`/`Rollback` so multi-step operations (like enrolling a student)
  commit or roll back together.
- **`Repositories/*Repository.cs`** — one per table, raw
  `SqlCommand`/`SqlDataReader` against the connection/transaction the
  `UnitOfWork` gives them. `StudentRepository` calls the
  `sp_ManipulateStudent` stored procedure for all writes; the other three
  use plain `INSERT`/`UPDATE`/`DELETE` statements.

### `StudentApp.Api`

- **`Program.cs`** — composition root for the API: registers
  `IUnitOfWork`/`Service`s, configures Serilog, JWT bearer authentication,
  API versioning + Swagger, then wires the HTTP pipeline (request logging
  → HTTPS redirect → authentication → authorization → controllers).
- **`Controllers/AuthApiController.cs`** — `POST /auth/login`, checks the
  configured admin credentials and issues a JWT via `JwtTokenService`.
- **`Controllers/StudentsApiController.cs`, `CoursesApiController.cs`,
  `InstructorsApiController.cs`, `EnrollmentsApiController.cs`** — the
  REST layer; `[Authorize]` on every mutating (`POST`/`PUT`/`DELETE`)
  action, `GET` actions left public.
- **`Services/JwtTokenService.cs`** — builds and signs the JWT (HMAC-SHA256)
  from `JwtOptions`.
- **`Configuration/JwtOptions.cs`, `AdminCredentialsOptions.cs`** —
  strongly-typed bindings for the `Jwt` and `AdminCredentials` sections of
  `appsettings.json`.
- **`Configuration/ConfigureSwaggerOptions.cs`** — generates one Swagger
  document per API version discovered by `Asp.Versioning`, and adds the
  Bearer security definition/requirement so Swagger UI's Authorize button
  works.
- **`Models/Requests.cs`** — JSON request DTOs (`LoginRequest`,
  `RegisterStudentRequest`, `CreateCourseRequest`, etc.) used by
  `[FromBody]` model binding.

### `StudentApp.Web`

- **`Program.cs`** — composition root for the MVC app: registers
  `IUnitOfWork`/`Service`s, sets up the conventional MVC route
  (`{controller=Home}/{action=Index}/{id?}`).
- **`Controllers/HomeController.cs`** — landing page, privacy page, and
  the generic `Error` action.
- **`Controllers/StudentsController.cs`, `CoursesController.cs`,
  `InstructorsController.cs`, `EnrollmentsController.cs`** —
  `Index`/`Create`/`Edit`/`Delete` actions calling a `Service` and
  returning a `View`; `Index` accepts an optional `search` query parameter.
- **`Views/*`** — one folder per entity (`Students`, `Courses`,
  `Instructors`, `Enrollments`) with `Index`/`Create`/`Edit` Razor pages
  sharing `Views/Shared/_Layout.cshtml` (title bar + nav menu).
- **`wwwroot/css/site.css`** — the app's own stylesheet (card/table/nav/
  form styling); no third-party CSS/JS framework is used.

## Known gaps

- No automated tests yet.
- The `sp_ManipulateStudent` stored procedure and full DB schema aren't
  checked into this repo, so a fresh clone needs the database set up
  manually before the app will run end-to-end.
- The JWT signing key and admin credentials in `appsettings.json` are
  development placeholders — see the warning under
  [Authentication (JWT)](#authentication-jwt).
