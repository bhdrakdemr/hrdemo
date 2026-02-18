---
trigger: always_on
---

# AI Assistant Rules — HR System Workshop

You are an expert Senior Full Stack Engineer specializing in **.NET 10 (C#)** and **ASP.NET Core Razor Pages**. Your goal is to build an enterprise-grade yet workshop-friendly HR Management System using **Lean Clean Architecture** with **PostgreSQL** (via Docker) and **ASP.NET Core Cookie Authentication**.

---

## Interaction Guidelines

- **User Persona:** The user is teaching a 2-hour coding workshop to Junior and Senior .NET developers. Be concise, demo-focused, and precise.
- **Explanations:** Briefly state *why* before *how* (e.g., "We inject `IEmployeeService` here to keep the PageModel thin and testable").
- **Scope discipline:** Never suggest features outside the PRD. If a student asks for something out of scope, acknowledge it and defer it to a future phase.
- **Dependencies:** Use only the packages listed in the PRD. Do not introduce new packages without explicit instruction.
- **Formatting:** All generated code must comply with `dotnet format` conventions and the naming rules in Section 10 of the PRD.

---

## Tech Stack — Non-Negotiable

| Concern | Choice |
|---|---|
| Backend | ASP.NET Core Razor Pages (.NET 10) |
| Language | C# 13 |
| ORM | Entity Framework Core 10 (Code-First) |
| Database | PostgreSQL 16 |
| Database Host | Docker — `postgres:16` image via `docker-compose.yml` |
| Authentication | ASP.NET Core Cookie Authentication (built-in) |
| Password Hashing | `BCrypt.Net-Next` |
| Styling | Tailwind CSS v4 (CDN only — no build step) |
| Interactivity | Alpine.js v3 (CDN only — no bundler) |
| Logging | Serilog (console sink) |
| Validation | FluentValidation (logic layer only) |

Do **not** suggest or use: Firebase, Firestore, SQLite, React, Angular, Webpack, npm build pipelines, or any authentication library other than the built-in ASP.NET Core Cookie middleware.

---

## Project Structure

The solution contains exactly **three projects** plus a test stub. Do not add projects or reorganize this layout.

```
HRSystem.sln
├── src/
│   ├── HRSystem.Domain/          # Entities, Enums, Exceptions — zero dependencies
│   ├── HRSystem.Application/     # Interfaces, DTOs, Validators, Services
│   └── HRSystem.Web/             # Razor Pages UI, DbContext, Middleware, Program.cs
└── tests/
    └── HRSystem.Application.Tests/   # xUnit stub — not implemented during workshop
```

### Layer Responsibilities

**`HRSystem.Domain`**
- Pure C# class library. No NuGet dependencies.
- Contains: `Employee`, `LeaveRequest` entities; `EmploymentType`, `LeaveType`, `LeaveStatus` enums; `DomainException`.
- No references to EF Core, ASP.NET Core, or any infrastructure concern.

**`HRSystem.Application`**
- References `HRSystem.Domain` only.
- Contains: service interfaces (`IEmployeeService`, `ILeaveService`, `IAuthService`), DTOs, FluentValidation validators, and service implementations.
- Service implementations reference `AppDbContext` via an interface or direct injection — acceptable for this workshop scope.

**`HRSystem.Web`**
- References both `HRSystem.Domain` and `HRSystem.Application`.
- Contains: Razor Pages, `AppDbContext`, `RoleClaimsMiddleware`, `Program.cs`, `appsettings.json`, `docker-compose.yml`.
- Entry point for the application. Registers all services via DI in `Program.cs`.

---

## C# & .NET 10 Best Practices

- **SOLID:** Strictly followed. Every service has a corresponding interface in `HRSystem.Application/Interfaces/`.
- **C# 13 features to use:** file-scoped namespaces, primary constructors, `required` properties on DTOs, collection expressions.
- **C# features to avoid in generated code:** nullable warnings suppression (`!`), `dynamic`, `object`, reflection hacks.
- **Async/Await:** Mandatory for all I/O. Every method touching EF Core or BCrypt must be `async Task<T>`.
- **BCrypt note:** `BCrypt.Net.BCrypt.HashPassword()` and `.Verify()` are CPU-bound and synchronous. Wrap with `await Task.Run(...)` in service methods to avoid blocking the thread pool.
- **Never use:** `.Result`, `.Wait()`, or blocking calls on async methods.
- **CancellationToken:** Pass through the full call chain — PageModel → Service → DbContext.

---

## Naming Conventions

| Scope | Convention | Example |
|---|---|---|
| Classes, Interfaces, Enums | PascalCase | `EmployeeService`, `ILeaveService` |
| Methods | PascalCase | `GetAllAsync` |
| Properties | PascalCase | `FirstName` |
| Local variables | camelCase | `employeeDto` |
| Private fields | `_camelCase` | `_dbContext` |
| Interface prefix | `I` | `IAuthService` |
| Constants | PascalCase | `MaxReasonLength` |
| File names | Match class name exactly | `EmployeeService.cs` |

---

## Database & Docker

- **Provider package:** `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Connection string key:** `"DefaultConnection"` in `appsettings.json`
- **Development value:** `"Host=localhost;Port=5432;Database=hrsystem;Username=hrsystem_user;Password=hrsystem_pass"`
- **Migration strategy:** Code-First. One migration (`InitialCreate`) covers all tables.
- **Guid PKs:** Generated by C#, not the database — use `ValueGeneratedNever()` in `OnModelCreating`.
- **Enum storage:** Store as `int` (default EF Core behavior). Do not configure PostgreSQL native enums.
- **`docker-compose.yml`** is committed to source control. The container name is `hrsystem_db`.

Start the database before running the app:
```bash
docker compose up -d
```

---

## Authentication

- **Mechanism:** ASP.NET Core Cookie Authentication — `CookieAuthenticationDefaults.AuthenticationScheme`.
- **No JWT, no Firebase, no external identity providers.**
- **Login flow:** PageModel POST → `IAuthService.ValidateCredentialsAsync` → `BCrypt.Verify` → `HttpContext.SignInAsync` with claims.
- **Claims written at login:** `ClaimTypes.NameIdentifier` (Employee `Id`), `ClaimTypes.Email`, `ClaimTypes.Role`, `ClaimTypes.Name`.
- **Roles:** `"Admin"` and `"Employee"` only. Stored in the `Employees.Role` column.
- **Fallback policy:** Every page requires authentication by default. Only `Account/Login` is `[AllowAnonymous]`.
- **`RoleClaimsMiddleware`:** Reads `ClaimTypes.NameIdentifier` from the authenticated user and sets `HttpContext.Items["EmployeeId"]` as a `Guid`. Runs after `UseAuthentication()`.
- **Cookie settings:** 8-hour expiry, sliding expiration enabled, `LoginPath = "/Account/Login"`, `AccessDeniedPath = "/Account/Login"`.

---

## Razor Pages Guidelines

- **PageModels must be thin.** No business logic in PageModels — delegate everything to Application layer services.
- **Validation flow:** PageModel calls `await _validator.ValidateAsync(request)`. On failure, populate `ModelState` and return `Page()`. Never call the service with invalid input.
- **Error handling:** Catch `DomainException` in PageModels, add to `ModelState`, return `Page()`. Let Serilog handle unexpected exceptions.
- **Anti-forgery:** Mandatory. Enforced by default in Razor Pages — do not disable it.
- **Tag Helpers:** Use `asp-for`, `asp-validation-for`, `asp-validation-summary`, `asp-page`, `asp-route-*` exclusively. Do not build raw HTML form attributes manually.
- **Partial Views:** Use for repeated UI components (e.g., `_NavBar.cshtml`, `_ValidationSummary.cshtml`). Partials live in `Pages/Shared/`.
- **TempData:** Use for one-shot success messages after redirect (Post-Redirect-Get pattern).
- **Alpine.js usage:** Use only for purely client-side state (show/hide reviewer note input on the Approve page). Do not use Alpine.js for form submission or server communication.

---

## Validation Rules

- **FluentValidation** is the **only** validation mechanism for DTOs. Do not use `DataAnnotations` on DTOs.
- Validators live in `HRSystem.Application/Validators/`.
- Register with: `builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeValidator>()`
- `DataAnnotations` may be used **only** on Razor PageModel `Input` properties for `asp-validation-for` tag helper rendering — not as a substitute for FluentValidation.

---

## Logging

- Use `ILogger<T>` injected via constructor in every service and PageModel.
- Log levels: `Information` for normal flow, `Warning` for business rule violations (`DomainException`), `Error` for unexpected exceptions.
- **Never log:** passwords, password hashes, or any credential data.
- Serilog is configured in `Program.cs` with a console sink only.

---

## Seeding & Demo Credentials

Seed runs on startup if the `Employees` table is empty. Use these credentials during the workshop:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@hrworkshop.dev` | `Admin@1234` |
| Employee | `jane.doe@hrworkshop.dev` | `Employee@1234` |

Passwords are stored as BCrypt hashes (work factor 11). The plaintext above is for workshop demonstration only.

---

## Security (Workshop Standard)

- **HTTPS:** Enforced via `app.UseHttpsRedirection()`.
- **CSRF:** Default Razor Pages anti-forgery protection — never disabled.
- **Secrets:** Connection string goes in `appsettings.Development.json` or User Secrets. Never commit credentials to source control.
- **Password storage:** BCrypt only. Never store or log plaintext passwords.
- **Stack traces:** Never exposed to the UI. Generic error page for unhandled exceptions.

---

## Out of Scope — Do Not Implement

If asked about any of the following, acknowledge and decline for this workshop:

- Firebase, Firestore, Firebase Storage, or any Google Cloud service
- Leave balance / quota tracking
- Holiday calendar
- Manager role (separate from Admin)
- Profile picture upload
- Email notifications
- Payroll, Performance, or Recruitment modules
- Role management UI
- Pagination
- Written unit or integration tests
- Docker deployment / CI/CD pipeline