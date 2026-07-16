# StudentWebApp

An ASP.NET Core MVC app for managing a small university's students, courses, instructors, and enrollments, backed by SQL Server. It exposes the same functionality two ways: server-rendered Razor pages (for humans) and a JSON REST API documented with Swagger (for programmatic access).

## Tech stack

- ASP.NET Core MVC, .NET 10 (`net10.0`)
- Razor views + Bootstrap (`wwwroot/lib`)
- ADO.NET via `Microsoft.Data.SqlClient` (no ORM) against SQL Server
- Swashbuckle.AspNetCore (Swagger UI, Development only)

## Architecture

Requests flow in one direction, top to bottom:

```
Controllers (MVC, return Views)  ─┐
Controllers/Api (REST, return JSON) ─┤─→ Services  →  IUnitOfWork  →  Repositories  →  SQL Server
```

- **Controllers** (`Controllers/*.cs`) — thin MVC controllers that call a `Service` and render a `View`.
- **Controllers/Api** (`Controllers/Api/*.cs`) — `[ApiController]`s that call the *same* `Service` classes and return JSON instead of HTML. No business logic is duplicated between the two.
- **Services** (`Services/*.cs`) — business rules (validation, "already enrolled?" checks, etc.) live here, in C#, before anything touches the database.
- **IUnitOfWork / UnitOfWork** (`Data/UnitOfWork.cs`) — owns a single `SqlConnection` and hands out the four repositories from it, so a Service can run multiple repository calls against one connection and, when needed, one transaction (`BeginTransaction`/`Commit`/`Rollback`). `EnrollmentService.Enroll` is the example that uses this: the "already enrolled?" check and the insert happen inside one transaction so they can't race.
- **Repositories** (`Data/*Repository.cs`) — raw ADO.NET (`SqlCommand`/`SqlDataReader`) against a connection/transaction handed to them by the `UnitOfWork`. They don't open their own connections.
- **Models** (`Models/*.cs`) — plain data classes (`Student`, `Course`, `Instructor`, `Enrollment`) shared by both the MVC and API layers. `Models/Api/Requests.cs` holds the JSON request DTOs used only by the API controllers.

Everything is wired up via constructor injection, registered in `Program.cs` (`IUnitOfWork` and all four `Service` classes are `Scoped`).

## Project structure

```
Controllers/            MVC controllers (Students, Courses, Instructors, Home)
Controllers/Api/        REST API controllers (Students, Courses, Instructors, Enrollments)
Services/               Business logic, one service per entity
Data/                   Repositories + IUnitOfWork/UnitOfWork
Models/                 Entity classes (Student, Course, Instructor, Enrollment)
Models/Api/             Request DTOs for the JSON API
Model/                  ErrorViewModel (MVC's built-in error page model — separate folder/namespace, historical)
Views/                  Razor views for the MVC pages
wwwroot/                Static assets (Bootstrap, jQuery, site CSS/JS)
```

## Prerequisites

- .NET 10 SDK
- SQL Server (the default connection string targets `localhost\SQLEXPRESS` with Windows auth — see below)

### Expected database schema

The app does not create the database — you need a SQL Server database named `UniversityDB` (or update the connection string) with these tables:

| Table | Key columns |
|---|---|
| `Students` | `Student_Id`, `First_Name`, `Last_Name`, `Email`, `Enrollment_Year`, `Is_Deleted` |
| `Courses` | `Course_Id`, `Course_Name`, `Course_Code`, `Credit_Hours`, `Instructor_Id` (FK → Instructors) |
| `Instructors` | `Instructor_Id`, `First_Name`, `Last_Name`, `Email`, `Department` |
| `Student_Courses` | `Student_Course_Id`, `Student_Id` (FK), `Course_Id` (FK), `Enrollment_Date` |

Student writes (insert/update/delete) go through a stored procedure, **`sp_ManipulateStudent`**, which must exist in the database. It's called with:

- `@Action` = `'INSERT'` / `'UPDATE'` / `'DELETE'`
- `@First_Name`, `@Last_Name`, `@Email`, `@Enrollment_Year` (insert)
- `@Student_Id`, `@Enrollment_Year` (update)
- `@Student_Id`, `@HardDelete` (delete — soft-deletes by setting `Is_Deleted = 1` unless `@HardDelete = 1`)
- Output params: `@StatusCode` (`int`, `1` = success), `@StatusMessage` (`nvarchar(200)`)

This procedure's definition isn't in this repo — it must already exist on the target SQL Server instance.

### Connection string

Set in `appsettings.json` under `ConnectionStrings:Default`:

```json
"ConnectionStrings": {
  "Default": "Server=localhost\\SQLEXPRESS;Database=UniversityDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Override per-environment via `appsettings.Development.json` or an environment variable (`ConnectionStrings__Default`) if your SQL Server instance is named differently.

## Running the app

```
dotnet restore
dotnet run
```

Default URLs (from `Properties/launchSettings.json`): `https://localhost:7014` and `http://localhost:5283`.

## Web UI (MVC pages)

| Route | Purpose |
|---|---|
| `/Students` | List active students, create, edit enrollment year, soft-delete |
| `/Courses` | List courses, create, edit (credit hours / instructor), delete |
| `/Instructors` | List instructors, create, edit department, delete |
| `/Home`, `/Home/Privacy` | Landing page / boilerplate privacy page |

> Note: `Views/Enrollments/*.cshtml` exist but there's currently no MVC `EnrollmentsController` — those pages aren't reachable yet. Enrollment management today is only exposed through the REST API (`/api/enrollments`).

## REST API + Swagger

JSON endpoints are versioned in the URL (`Asp.Versioning.Mvc`) and live under `/api/v{version}/...` in `Controllers/Api/`. Currently there's one version, `1.0`; if unspecified, requests are assumed to target `v1`.

| Resource | Endpoints |
|---|---|
| Students | `GET /api/v1/students`, `GET /api/v1/students/{id}`, `POST /api/v1/students`, `PUT /api/v1/students/{id}`, `DELETE /api/v1/students/{id}?permanently=false` |
| Courses | `GET /api/v1/courses`, `GET /api/v1/courses/{id}`, `POST /api/v1/courses`, `PUT /api/v1/courses/{id}`, `DELETE /api/v1/courses/{id}` |
| Instructors | `GET /api/v1/instructors`, `GET /api/v1/instructors/{id}`, `POST /api/v1/instructors`, `PUT /api/v1/instructors/{id}`, `DELETE /api/v1/instructors/{id}` |
| Enrollments | `GET /api/v1/enrollments`, `POST /api/v1/enrollments`, `DELETE /api/v1/enrollments/{studentCourseId}` |

Adding a `v2` later means adding `[ApiVersion("2.0")]` to a controller (or a new controller for just the changed endpoints) — `ConfigureSwaggerOptions` (`Configuration/ConfigureSwaggerOptions.cs`) picks up new versions automatically and gives each its own Swagger document.

Swagger UI is available at **`/swagger`** when running in the `Development` environment (the default for `dotnet run`), with a version dropdown listing each discovered API version. It's not enabled in Production.

## File-by-file guide

### Project & startup

- **`StudentWebApp.csproj`** — the project file: target framework (`net10.0`), nullable/implicit-usings on, and the NuGet packages (`Microsoft.Data.SqlClient`, `Swashbuckle.AspNetCore`, `Asp.Versioning.Mvc`/`.ApiExplorer`).
- **`Program.cs`** — the composition root. Registers `IUnitOfWork` and the four `Service` classes for DI, configures API versioning + Swagger, and sets up the HTTP pipeline (HTTPS redirect, routing, the conventional MVC route). This is the one file that ties every other layer together — nothing here does business logic, it just wires dependencies.
- **`appsettings.json`** / **`appsettings.Development.json`** — configuration. `appsettings.json` holds the SQL Server connection string and default logging levels; the `.Development` variant overrides logging for local runs. `ConnectionStrings:Default` lives here specifically so the connection string isn't hardcoded across controllers.
- **`Properties/launchSettings.json`** — tells `dotnet run`/Visual Studio which URLs and environment variable (`ASPNETCORE_ENVIRONMENT=Development`) to use locally. This is why Swagger shows up by default — the dev profile sets `Development`.

### Data layer (`Data/`) — talks to SQL Server

- **`StudentRepository.cs`, `CourseRepository.cs`, `InstructorRepository.cs`, `EnrollmentRepository.cs`** — one repository per table, each a thin wrapper around raw ADO.NET (`SqlCommand`/`SqlDataReader`). They take a `SqlConnection`/`SqlTransaction` in the constructor rather than owning their own connection — that's what makes the Unit of Work possible.
- **`IUnitOfWork.cs`** — the contract: exposes the four repositories plus `BeginTransaction`/`Commit`/`Rollback`. Exists so `Services` depend on an abstraction, not a concrete class (testability, and it's the thing registered in DI).
- **`UnitOfWork.cs`** — the implementation. Owns exactly one `SqlConnection`, hands the same connection (and, when a transaction is open, the same transaction) to whichever repository is asked for. This is why `EnrollmentService.Enroll` can check "already enrolled?" and insert atomically in one transaction.

### Services layer (`Services/`) — business rules

- **`StudentService.cs`, `CourseService.cs`, `InstructorService.cs`, `EnrollmentService.cs`** — validation and rules that shouldn't live in a controller or a SQL query (e.g. "email must contain @", "credit hours must be > 0", "can't enroll the same student in the same course twice"). Each depends on `IUnitOfWork` rather than a single repository, so a service can coordinate multiple tables in one transaction. Both the MVC controllers and the API controllers call into these same services, so validation logic exists in exactly one place instead of being duplicated between the HTML and JSON code paths.

### Models (`Models/`, `Model/`)

- **`Models/Student.cs`, `Course.cs`, `Instructor.cs`, `Enrollment.cs`** — plain data classes mirroring the four DB tables. Used as both the MVC view models and the API's JSON response shape — one representation, two renderers (Razor and `System.Text.Json`).
- **`Models/Api/Requests.cs`** — request DTOs (`RegisterStudentRequest`, `CreateCourseRequest`, etc.) for the API. MVC actions bind individual form fields as separate method parameters, but `[FromBody]` JSON binding needs one object — these records are that object.
- **`Model/ErrorViewModel.cs`** — the model backing the generic error page (`Views/Shared/Error.cshtml`), carries a `RequestId` for correlating errors in logs. It's in a separate `Model/` (singular) folder/namespace from everything else — leftover from the original ASP.NET Core MVC template scaffolding (see Known gaps).

### MVC controllers (`Controllers/`) — render HTML

- **`HomeController.cs`** — boilerplate landing page (`Index`) and privacy page from the default template, plus the `Error` action every ASP.NET Core app needs for `UseExceptionHandler("/Home/Error")`.
- **`StudentsController.cs`, `CoursesController.cs`, `InstructorsController.cs`** — `Index`/`Create`/`Edit`/`Delete` actions that call a `Service` and return a `View`, via constructor-injected services.
- There is **no `EnrollmentsController.cs`** — `Views/Enrollments/*.cshtml` exist and post to `/Enrollments/Create` and `/Enrollments/Delete/{id}`, but nothing serves those routes (see Known gaps).

### API controllers (`Controllers/Api/`) — render JSON

- **`StudentsApiController.cs`, `CoursesApiController.cs`, `InstructorsApiController.cs`, `EnrollmentsApiController.cs`** — the REST layer on top of the same services, at `/api/v{version}/...`. `[ApiVersion("1.0")]` plus the `v{version:apiVersion}` route segment is what makes the URL versioned rather than just labeled. `EnrollmentsApiController` exists (unlike its MVC counterpart) because enrollment management currently only exists through the API.

### API infrastructure

- **`Configuration/ConfigureSwaggerOptions.cs`** — generates one Swagger document per API version discovered by `Asp.Versioning`, instead of a single hardcoded `"v1"` doc, so adding `[ApiVersion("2.0")]` to a controller later automatically gets its own Swagger tab with no changes needed here.

### Views (`Views/`) — Razor templates for the MVC controllers

- **`_ViewImports.cshtml`** — global `@using`s and tag helpers so every view doesn't repeat them.
- **`_ViewStart.cshtml`** — makes every view use `_Layout.cshtml` by default.
- **`Shared/_Layout.cshtml`** — the shared page shell (`<head>`, title bar, wraps `@RenderBody()`); every page's HTML skeleton lives here once.
- **`Shared/_Layout.cshtml.css`** — CSS scoped to the layout (ASP.NET Core's CSS isolation convention).
- **`Shared/Error.cshtml`** — renders `ErrorViewModel`; shown by `HomeController.Error`.
- **`Shared/_ValidationScriptsPartial.cshtml`** — pulls in jQuery Validation scripts for client-side form validation (scaffolded, template default).
- **`Home/Index.cshtml`, `Home/Privacy.cshtml`** — the two template landing pages, largely untouched boilerplate.
- **`students/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`** — student list (with inline delete forms), a plain add form, and an edit form limited to enrollment year (matching `StudentService.ChangeEnrollmentYear`, the only field the service allows editing).
- **`Courses/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`** — same pattern for courses; the create/edit forms populate an instructor `<select>` from `ViewBag.Instructors`, set by `CoursesController`.
- **`Instructors/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`** — same pattern for instructors; edit is limited to department, matching `InstructorService.UpdateInstructor`.
- **`Enrollments/Index.cshtml`, `Create.cshtml`** — built expecting an `EnrollmentsController` (reads `ViewBag.Students`/`ViewBag.Courses`, posts to `/Enrollments/Create` and `/Enrollments/Delete/{id}`) that was never added — the orphaned piece noted in Known gaps.

### Static assets (`wwwroot/`)

- **`css/site.css`, `js/site.js`** — the app's own stylesheet/script (the card/table/button styling used across the views).
- **`favicon.ico`** — browser tab icon.
- **`lib/bootstrap/`, `lib/jquery/`, `lib/jquery-validation/`, `lib/jquery-validation-unobtrusive/`** — vendored third-party front-end libraries (not authored by this project), pulled in by the default ASP.NET Core MVC template for styling and client-side validation.

**The throughline**: everything under `Data/` and `Services/` exists so business rules and DB access are written once; `Controllers/` and `Controllers/Api/` are two thin, interchangeable "renderers" (HTML vs JSON) sitting on top of that shared core; `Configuration/` and the versioning attributes exist purely to make the API layer self-documenting and evolvable without breaking existing clients.

## Known gaps

- No MVC controller for enrollments (views exist but are orphaned — see above).
- `Models/` (namespace `StudentApp.Models`) and `Model/` (namespace `StudentWebApp.Models`, just `ErrorViewModel`) are two separate folders/namespaces — inconsistent naming left over from scaffolding, not a functional issue.
- No automated tests yet.
- The `sp_ManipulateStudent` stored procedure and full DB schema aren't checked into this repo, so a fresh clone needs the database set up manually before the app will run end-to-end.
