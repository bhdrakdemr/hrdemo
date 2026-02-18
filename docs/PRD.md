# Product Requirements Document (PRD)
## HR Management System — AI-Assisted Coding Workshop Edition

**Version:** 2.1.0
**Status:** Approved for Workshop
**Last Updated:** February 17, 2026
**Workshop Duration:** 2 Hours
**Audience:** Junior & Senior .NET Developers

---

## 0. Workshop Context & AI Tooling

This project is built using **AI-Assisted Coding** (e.g., GitHub Copilot, Claude, Cursor). The purpose is to demonstrate how AI tools accelerate enterprise-grade development — not to replace understanding of the codebase.

**Ground rules for AI usage during the workshop:**

- Always read and understand AI-generated code before accepting it.
- Prompt the AI with context: share file names, method signatures, and intent.
- Use AI to generate boilerplate (DTOs, validators, migrations) and focus human attention on architecture decisions.
- When AI output is wrong, correct it explicitly in your prompt and iterate.

---

## 1. Executive Summary

Build a minimal but production-structured **HR Management System** covering two core modules:

1. **Employee Profile Management** — Create and list employees.
2. **Leave Request Management** — Submit and approve/reject leave requests.

The application uses **.NET 10 (ASP.NET Core Web API)** for the backend and **Razor Pages** for the frontend. Authentication uses **ASP.NET Core Cookie Authentication** with username/password stored in the database. The database is **PostgreSQL**, running locally via a **Docker container**. The architecture follows **Clean Architecture** principles to ensure the codebase is maintainable, testable, and extensible — the same structure a team would use in production.

> **Scope discipline:** Every feature listed in this document is required. Every feature NOT listed is out of scope for the workshop. Do not add features mid-session.

---

## 2. Technical Stack — Definitive Choices

| Layer | Technology | Version | Justification |
|---|---|---|---|
| Backend Framework | ASP.NET Core Web API | .NET 10 | LTS, performance, industry standard |
| Language | C# | 13 | Latest stable with .NET 10 |
| ORM | Entity Framework Core | 10 | Code-First, migration support |
| Database | PostgreSQL | 16 | Production-standard relational DB |
| Database Host | Docker (`postgres:16` image) | — | Zero install, consistent across machines |
| Frontend | ASP.NET Core Razor Pages | .NET 10 | Server-side, no SPA complexity |
| UI Styling | Tailwind CSS | v4 (CDN) | Utility-first, no build step via CDN |
| Interactivity | Alpine.js | v3 (CDN) | Minimal JS, no bundler needed |
| Authentication | ASP.NET Core Cookie Authentication | .NET 10 built-in | Email/password, no external dependencies |
| Password Hashing | `BCrypt.Net-Next` | Latest | Industry-standard hashing, simple API |
| Logging | Serilog | — | Structured logging, console sink |
| Validation | FluentValidation | — | Decoupled, testable validation rules |

> **No separate React/Angular frontend.** Razor Pages keeps the stack unified and reduces workshop complexity without sacrificing professional structure.

> **No external auth providers.** Cookie authentication keeps the stack self-contained — no Firebase project setup, no service accounts, no CDN auth scripts. Every participant runs identically.

---

## 3. Solution Structure — Definitive Layout

The solution follows **Lean Clean Architecture** with three projects.

```
HRSystem.sln
│
├── src/
│   ├── HRSystem.Domain/          # .NET Class Library
│   │   ├── Entities/
│   │   │   ├── Employee.cs
│   │   │   └── LeaveRequest.cs
│   │   ├── Enums/
│   │   │   ├── EmploymentType.cs
│   │   │   ├── LeaveType.cs
│   │   │   └── LeaveStatus.cs
│   │   └── Exceptions/
│   │       └── DomainException.cs
│   │
│   ├── HRSystem.Application/     # .NET Class Library
│   │   ├── Interfaces/
│   │   │   ├── IEmployeeService.cs
│   │   │   └── ILeaveService.cs
│   │   ├── DTOs/
│   │   │   ├── EmployeeDto.cs
│   │   │   ├── CreateEmployeeRequest.cs
│   │   │   ├── LeaveRequestDto.cs
│   │   │   └── CreateLeaveRequest.cs
│   │   ├── Validators/
│   │   │   ├── CreateEmployeeValidator.cs
│   │   │   └── CreateLeaveRequestValidator.cs
│   │   └── Services/
│   │       ├── EmployeeService.cs
│   │       └── LeaveService.cs
│   │
│   └── HRSystem.Web/             # ASP.NET Core Web App (Razor Pages)
│       ├── Pages/
│       │   ├── Account/
│       │   │   ├── Login.cshtml
│       │   │   └── Login.cshtml.cs
│       │   ├── Employees/
│       │   │   ├── Index.cshtml        (list all employees)
│       │   │   ├── Index.cshtml.cs
│       │   │   ├── Create.cshtml
│       │   │   ├── Create.cshtml.cs
│       │   │   ├── Detail.cshtml       (view one employee)
│       │   │   └── Detail.cshtml.cs
│       │   ├── Leave/
│       │   │   ├── Index.cshtml        (list my leave requests)
│       │   │   ├── Index.cshtml.cs
│       │   │   ├── Apply.cshtml
│       │   │   ├── Apply.cshtml.cs
│       │   │   ├── Approve.cshtml      (admin: list pending requests)
│       │   │   └── Approve.cshtml.cs
│       │   └── Shared/
│       │       ├── _Layout.cshtml
│       │       ├── _NavBar.cshtml
│       │       └── _ValidationSummary.cshtml
│       ├── Data/
│       │   └── AppDbContext.cs
│       ├── Middleware/
│       │   └── RoleClaimsMiddleware.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── Program.cs
│
└── tests/
    └── HRSystem.Application.Tests/   # xUnit (Stub — not built during workshop)
        └── EmployeeServiceTests.cs
```

> The `tests/` project is created as an empty stub to show professional project structure. No tests are written during the workshop.

---

## 4. Domain Layer — Entities & Enums

### 4.1 `Employee` Entity

```
Entity: Employee
Table:  Employees
```

| Property | C# Type | Constraints | Notes |
|---|---|---|---|
| `Id` | `Guid` | PK, required | Auto-generated |
| `FirstName` | `string` | Required, max 100 chars | — |
| `LastName` | `string` | Required, max 100 chars | — |
| `Email` | `string` | Required, unique, max 255 chars | Used for login |
| `PhoneNumber` | `string?` | Optional, max 20 chars | — |
| `DateOfBirth` | `DateOnly` | Required | — |
| `DateOfJoining` | `DateOnly` | Required | — |
| `Department` | `string` | Required, max 100 chars | — |
| `JobTitle` | `string` | Required, max 100 chars | — |
| `EmploymentType` | `EmploymentType` | Required, enum | — |
| `IsActive` | `bool` | Required, default `true` | Soft-delete flag |
| `ProfilePictureUrl` | `string?` | Optional, max 500 chars | External URL only — no upload UI in MVP |
| `PasswordHash` | `string` | Required, max 255 chars | BCrypt hash — never store plaintext |
| `Role` | `string` | Required, max 50 chars | `"Admin"` or `"Employee"` |
| `CreatedAt` | `DateTime` | Required, UTC | Set on create, never updated |
| `UpdatedAt` | `DateTime` | Required, UTC | Updated on every save |

### 4.2 `LeaveRequest` Entity

```
Entity: LeaveRequest
Table:  LeaveRequests
```

| Property | C# Type | Constraints | Notes |
|---|---|---|---|
| `Id` | `Guid` | PK, required | Auto-generated |
| `EmployeeId` | `Guid` | Required, FK → Employee.Id | — |
| `Employee` | `Employee` | Navigation property | EF Core navigation |
| `LeaveType` | `LeaveType` | Required, enum | — |
| `StartDate` | `DateOnly` | Required | Inclusive |
| `EndDate` | `DateOnly` | Required | Inclusive |
| `DurationDays` | `int` | Required, computed | Calculated by service, not user-input |
| `Reason` | `string` | Required, max 500 chars | — |
| `Status` | `LeaveStatus` | Required, default `Pending` | — |
| `ReviewerNote` | `string?` | Optional, max 500 chars | Admin note on approval/rejection |
| `CreatedAt` | `DateTime` | Required, UTC | — |
| `UpdatedAt` | `DateTime` | Required, UTC | — |

### 4.3 Enums

```csharp
// HRSystem.Domain/Enums/EmploymentType.cs
public enum EmploymentType { FullTime, PartTime, Contractor, Intern }

// HRSystem.Domain/Enums/LeaveType.cs
public enum LeaveType { Annual, Sick, Unpaid }

// HRSystem.Domain/Enums/LeaveStatus.cs
public enum LeaveStatus { Pending, Approved, Rejected }
```

---

## 5. Application Layer — DTOs, Interfaces & Services

### 5.1 DTOs

**`EmployeeDto`** — used for all read operations (list, detail).

| Field | Type |
|---|---|
| `Id` | `Guid` |
| `FullName` | `string` (computed: `FirstName + " " + LastName`) |
| `Email` | `string` |
| `Department` | `string` |
| `JobTitle` | `string` |
| `EmploymentType` | `string` (enum display name) |
| `DateOfJoining` | `DateOnly` |
| `IsActive` | `bool` |
| `ProfilePictureUrl` | `string?` |

**`CreateEmployeeRequest`** — payload for creating an employee.

| Field | Type | Validation Rule |
|---|---|---|
| `FirstName` | `string` | Required, 1–100 chars |
| `LastName` | `string` | Required, 1–100 chars |
| `Email` | `string` | Required, valid email format |
| `PhoneNumber` | `string?` | Optional, max 20 chars |
| `DateOfBirth` | `DateOnly` | Required, must be in the past, employee must be ≥ 18 years old |
| `DateOfJoining` | `DateOnly` | Required, must not be more than 30 days in the future |
| `Department` | `string` | Required, 1–100 chars |
| `JobTitle` | `string` | Required, 1–100 chars |
| `EmploymentType` | `EmploymentType` | Required, must be a valid enum value |
| `Password` | `string` | Required, 8–72 chars, min 1 uppercase, 1 digit |
| `Role` | `string` | Required, must be exactly `"Admin"` or `"Employee"` |

**`LeaveRequestDto`** — used for all read operations.

| Field | Type |
|---|---|
| `Id` | `Guid` |
| `EmployeeName` | `string` |
| `LeaveType` | `string` |
| `StartDate` | `DateOnly` |
| `EndDate` | `DateOnly` |
| `DurationDays` | `int` |
| `Reason` | `string` |
| `Status` | `string` |
| `ReviewerNote` | `string?` |

**`CreateLeaveRequest`** — payload for submitting a leave request.

| Field | Type | Validation Rule |
|---|---|---|
| `LeaveType` | `LeaveType` | Required, must be a valid enum value |
| `StartDate` | `DateOnly` | Required, must be today or in the future |
| `EndDate` | `DateOnly` | Required, must be ≥ `StartDate` |
| `Reason` | `string` | Required, 10–500 chars |

**`UpdateLeaveStatusRequest`** — payload for approving or rejecting a request.

| Field | Type | Validation Rule |
|---|---|---|
| `Status` | `LeaveStatus` | Required, must be `Approved` or `Rejected` (not `Pending`) |
| `ReviewerNote` | `string?` | Optional, max 500 chars |

### 5.2 Service Interfaces

**`IEmployeeService`**

```csharp
Task<IEnumerable<EmployeeDto>> GetAllAsync();
Task<EmployeeDto?> GetByIdAsync(Guid id);
Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request);
Task<bool> DeactivateAsync(Guid id);   // soft-delete: sets IsActive = false
```

**`ILeaveService`**

```csharp
Task<IEnumerable<LeaveRequestDto>> GetByEmployeeIdAsync(Guid employeeId);
Task<IEnumerable<LeaveRequestDto>> GetAllPendingAsync();     // Admin only
Task<LeaveRequestDto> CreateAsync(Guid employeeId, CreateLeaveRequest request);
Task<LeaveRequestDto> UpdateStatusAsync(Guid leaveId, UpdateLeaveStatusRequest request);
```

**`IAuthService`**

```csharp
Task<Employee?> ValidateCredentialsAsync(string email, string password);
// Returns the Employee entity if credentials are valid; null otherwise.
// Internally calls BCrypt.Verify(password, employee.PasswordHash).
```

### 5.3 Duration Calculation Rule

`DurationDays` is calculated by `LeaveService.CreateAsync`. It counts calendar days inclusively between `StartDate` and `EndDate`, excluding Saturdays and Sundays.

```
DurationDays = (EndDate - StartDate + 1) days, where DayOfWeek is not Saturday or Sunday
```

Holidays are **not** considered in the MVP. This rule is implemented entirely inside `LeaveService` and is never delegated to the frontend or the database.

---

## 6. Infrastructure — Database & Docker

### 6.1 Docker Setup

PostgreSQL runs in a Docker container. Every workshop participant starts the database with a single command — no PostgreSQL installation required.

**`docker-compose.yml`** — placed in the solution root (`/`):

```yaml
services:
  postgres:
    image: postgres:16
    container_name: hrsystem_db
    environment:
      POSTGRES_DB: hrsystem
      POSTGRES_USER: hrsystem_user
      POSTGRES_PASSWORD: hrsystem_pass
    ports:
      - "5432:5432"
    volumes:
      - hrsystem_pgdata:/var/lib/postgresql/data

volumes:
  hrsystem_pgdata:
```

**Start command:**
```bash
docker compose up -d
```

**Stop command (data is preserved in the named volume):**
```bash
docker compose down
```

**Verify the container is running:**
```bash
docker ps
```

> The `docker-compose.yml` is committed to source control. The credentials above are development-only and must never be reused in production.

### 6.2 `AppDbContext`

Located in `HRSystem.Web/Data/AppDbContext.cs`.

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
}
```

### 6.3 EF Core Configuration Rules

- **Database provider:** `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Connection string key:** `"DefaultConnection"` in `appsettings.json`
  - Development value: `"Host=localhost;Port=5432;Database=hrsystem;Username=hrsystem_user;Password=hrsystem_pass"`
- **Migration strategy:** Code-First. Run `dotnet ef migrations add InitialCreate` after model definition. A single migration covers both tables.
- `Guid` primary keys are generated by C# (not the database): `ValueGeneratedNever()` in `OnModelCreating`.
- `DateOnly` is supported natively in EF Core 10 with Npgsql.
- `enum` columns: PostgreSQL enums are complex — store enums as `int` (default EF Core behavior) for simplicity.
- Unique constraints on `Employee.Email` must be defined in `OnModelCreating`.

### 6.4 `OnModelCreating` Requirements

```
Employee:
  - Email: HasMaxLength(255), IsRequired, HasIndex (unique)
  - PasswordHash: HasMaxLength(255), IsRequired
  - Role: HasMaxLength(50), IsRequired
  - FirstName, LastName: HasMaxLength(100), IsRequired
  - ProfilePictureUrl: HasMaxLength(500), IsRequired(false)

LeaveRequest:
  - HasOne(Employee).WithMany(LeaveRequests).HasForeignKey(EmployeeId).OnDelete(Restrict)
  - Reason: HasMaxLength(500), IsRequired
  - ReviewerNote: HasMaxLength(500), IsRequired(false)
```

### 6.5 Required NuGet Packages (Infrastructure)

```
Npgsql.EntityFrameworkCore.PostgreSQL
BCrypt.Net-Next
```

---

## 7. Authentication — Cookie Authentication

### 7.1 How It Works

1. The user submits their email and password via the **Login Razor Page** (`Account/Login`).
2. The `Login.cshtml.cs` PageModel calls `IAuthService.ValidateCredentialsAsync(email, password)`.
3. `AuthService` looks up the employee by email and verifies the password using `BCrypt.Net.BCrypt.Verify(password, employee.PasswordHash)`.
4. If valid, the PageModel calls `HttpContext.SignInAsync(...)`, creating an encrypted cookie containing the user's `Id`, `Email`, and `Role` as claims.
5. All subsequent requests carry this cookie. ASP.NET Core validates it automatically and populates `HttpContext.User`.
6. On logout, `HttpContext.SignOutAsync()` clears the cookie.

### 7.2 Claims Written at Login

| Claim Type | Value | Source |
|---|---|---|
| `ClaimTypes.NameIdentifier` | `employee.Id.ToString()` | Database |
| `ClaimTypes.Email` | `employee.Email` | Database |
| `ClaimTypes.Role` | `employee.Role` (`"Admin"` or `"Employee"`) | Database |
| `ClaimTypes.Name` | `employee.FirstName + " " + employee.LastName` | Database |

These claims are read throughout the application via `HttpContext.User.FindFirst(...)` and `User.IsInRole("Admin")` in Razor Pages.

### 7.3 `RoleClaimsMiddleware`

A lightweight middleware (`HRSystem.Web/Middleware/RoleClaimsMiddleware.cs`) that reads the authenticated user's `EmployeeId` claim and attaches it to `HttpContext.Items["EmployeeId"]` as a `Guid` for convenient access in PageModels.

```
If HttpContext.User.Identity.IsAuthenticated:
  Parse ClaimTypes.NameIdentifier → Guid
  Set HttpContext.Items["EmployeeId"] = parsedGuid
Else:
  Do nothing — pipeline continues
```

### 7.4 Authorization Policy

| Page | Required Role |
|---|---|
| `Account/Login` | Anonymous (no `[Authorize]`) |
| `Employees/Index` | `Admin` |
| `Employees/Create` | `Admin` |
| `Employees/Detail` | `Admin` |
| `Leave/Index` | Authenticated (any role) |
| `Leave/Apply` | Authenticated (any role) |
| `Leave/Approve` | `Admin` |

Configure the fallback policy in `Program.cs`:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
```

This means every page requires authentication by default. Only `Account/Login` is explicitly marked `[AllowAnonymous]`.

### 7.5 Cookie Configuration (`Program.cs`)

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
```

### 7.6 Required NuGet Packages (Auth)

No additional packages. `Microsoft.AspNetCore.Authentication.Cookies` is included in the ASP.NET Core framework.

---

## 8. Pages & UI Requirements

All pages use `_Layout.cshtml` which includes the shared navigation bar. Tailwind CSS and Alpine.js are loaded via CDN in `_Layout.cshtml`.

### 8.1 `_NavBar.cshtml` (Partial)

Displays:
- App name: **"HR System"**
- Link: **Employees** (visible to Admin only)
- Link: **My Leave** (visible to all authenticated users)
- Link: **Approve Leave** (visible to Admin only)
- Link: **Logout**

Visibility is controlled by reading `User.IsInRole("Admin")` in Razor.

### 8.2 `Account/Login` Page

**Purpose:** Allow user to authenticate with email and password.

**Elements:**
- Email input field (`asp-for="Input.Email"`)
- Password input field (`asp-for="Input.Password"`, type `password`)
- "Sign In" button
- `asp-validation-summary="All"` to display auth errors

**Behavior:**
- Decorated with `[AllowAnonymous]`.
- On GET: renders empty form. If user is already authenticated, redirects to `/Employees`.
- On POST: calls `IAuthService.ValidateCredentialsAsync(email, password)`. If valid, calls `HttpContext.SignInAsync(...)` with the claims listed in Section 7.2, then redirects to `/Employees/Index`. If invalid, adds `"Invalid email or password."` to `ModelState` and returns `Page()`.
- Anti-forgery token: required (default Razor Pages behavior).

### 8.3 `Employees/Index` Page

**Access:** Admin only (`[Authorize(Roles = "Admin")]`).

**Purpose:** List all employees.

**Elements:**
- Page title: "Employees"
- "Add Employee" button → links to `Employees/Create`
- Table with columns: Full Name | Department | Job Title | Employment Type | Joined | Status (Active/Inactive) | Actions
- Each row has a "View" link → `Employees/Detail?id={id}` and a "Deactivate" button (POST form, visible only if `IsActive == true`).
- Empty state message: "No employees found." displayed when the list is empty.

### 8.4 `Employees/Create` Page

**Access:** Admin only.

**Purpose:** Create a new employee record.

**Form fields:** `FirstName`, `LastName`, `Email`, `PhoneNumber` (optional), `DateOfBirth`, `DateOfJoining`, `Department`, `JobTitle`, `EmploymentType` (dropdown), `Password`, `Role` (dropdown: `Admin` / `Employee`).

**Behavior:**
- On GET: renders empty form.
- On POST: calls `IEmployeeService.CreateAsync`. On success, redirects to `Employees/Index` with a TempData success message. On validation failure, re-renders the form with field-level error messages using `asp-validation-for` tag helpers.
- Anti-forgery token: required (default Razor Pages behavior).

### 8.5 `Employees/Detail` Page

**Access:** Admin only.

**Purpose:** View a single employee's full profile.

**Elements:**
- All employee fields displayed as read-only labeled values.
- Profile picture displayed if `ProfilePictureUrl` is not null; otherwise, show a placeholder avatar (gray circle with initials).
- "Back to List" link.

### 8.6 `Leave/Index` Page

**Access:** All authenticated users.

**Purpose:** Show the current user's leave request history.

**Elements:**
- Page title: "My Leave Requests"
- "Apply for Leave" button → links to `Leave/Apply`
- Table with columns: Type | Start Date | End Date | Duration (days) | Status | Reason
- Status displayed as a colored badge: `Pending` = yellow, `Approved` = green, `Rejected` = red.
- Empty state message: "You have no leave requests."

**Behavior:** Fetches only requests belonging to the authenticated user's `EmployeeId`.

### 8.7 `Leave/Apply` Page

**Access:** All authenticated users.

**Purpose:** Submit a new leave request.

**Form fields:** `LeaveType` (dropdown), `StartDate`, `EndDate`, `Reason` (textarea).

**Behavior:**
- On GET: renders empty form.
- On POST: resolves the current user's `EmployeeId` from `HttpContext.User` claims, calls `ILeaveService.CreateAsync`. On success, redirects to `Leave/Index`. On validation failure, re-renders form with errors.

### 8.8 `Leave/Approve` Page

**Access:** Admin only.

**Purpose:** View and act on all pending leave requests.

**Elements:**
- Page title: "Pending Leave Requests"
- Table with columns: Employee Name | Type | Start | End | Duration | Reason | Actions
- Each row has an **Approve** button and a **Reject** button, both as POST forms.
- Each button reveals (via Alpine.js `x-show`) an optional text input for `ReviewerNote` before confirming submission.
- Empty state: "No pending requests."

---

## 9. Data Seeding

On application startup (in `Program.cs`, after `app.MigrateDatabase()` is called), seed the following data if the `Employees` table is empty.

Passwords are hashed at seed time using `BCrypt.Net.BCrypt.HashPassword(plaintext, workFactor: 11)`. **Never store plaintext passwords in the database or in source code.**

**Admin Employee:**

| Field | Value |
|---|---|
| `FirstName` | `Admin` |
| `LastName` | `User` |
| `Email` | `admin@hrworkshop.dev` |
| `Password` (seed only) | `Admin@1234` |
| `PasswordHash` | BCrypt hash of `Admin@1234` |
| `Role` | `Admin` |
| `Department` | `Human Resources` |
| `JobTitle` | `HR Manager` |
| `EmploymentType` | `FullTime` |
| `DateOfJoining` | `2024-01-01` |
| `DateOfBirth` | `1990-01-01` |
| `IsActive` | `true` |

**Regular Employee:**

| Field | Value |
|---|---|
| `FirstName` | `Jane` |
| `LastName` | `Doe` |
| `Email` | `jane.doe@hrworkshop.dev` |
| `Password` (seed only) | `Employee@1234` |
| `PasswordHash` | BCrypt hash of `Employee@1234` |
| `Role` | `Employee` |
| `Department` | `Engineering` |
| `JobTitle` | `Software Engineer` |
| `EmploymentType` | `FullTime` |
| `DateOfJoining` | `2024-06-15` |
| `DateOfBirth` | `1995-03-22` |
| `IsActive` | `true` |

> The plaintext passwords above (`Admin@1234`, `Employee@1234`) are for workshop use only. They are documented here so every participant uses the same credentials. Do not use these credentials in any other environment.

---

## 10. Coding Standards

### 10.1 Naming Conventions

| Scope | Convention | Example |
|---|---|---|
| Classes, Interfaces, Enums | PascalCase | `EmployeeService`, `ILeaveService` |
| Methods | PascalCase | `GetAllAsync` |
| Properties | PascalCase | `FirstName` |
| Local variables | camelCase | `employeeDto` |
| Private fields | `_camelCase` | `_dbContext` |
| Interface prefix | `I` | `IEmployeeService` |
| Constants | PascalCase | `MaxReasonLength` |

### 10.2 Async Rules

- **Every** method that performs I/O (database read/write, BCrypt hashing) must be `async Task<T>` or `async Task`.
- Never use `.Result` or `.Wait()` — these block threads and cause deadlocks under load.
- Always pass `CancellationToken` through the call chain from PageModel to Service to DbContext.

> **Note on BCrypt:** `BCrypt.Net.BCrypt.HashPassword()` and `BCrypt.Net.BCrypt.Verify()` are CPU-bound (synchronous). Wrap them with `await Task.Run(...)` in the service layer to avoid blocking the thread pool.

### 10.3 Dependency Injection

- Register all services in `Program.cs` using `builder.Services.AddScoped<IEmployeeService, EmployeeService>()`.
- All services receive dependencies via constructor injection only. No service locator pattern.

### 10.4 Error Handling

- Service methods throw `DomainException` (defined in `HRSystem.Domain/Exceptions/`) for business rule violations (e.g., leave request end date before start date).
- PageModel handlers catch `DomainException` and add the error to `ModelState` before returning `Page()`.
- Unhandled exceptions are logged by Serilog and result in a generic error page. No stack traces are shown to the user.

### 10.5 Validation

- FluentValidation validators (`CreateEmployeeValidator`, `CreateLeaveRequestValidator`) are the **single source of truth** for input rules.
- Validators are registered via `builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeValidator>()`.
- PageModel calls `await _validator.ValidateAsync(request)` before calling the service. If invalid, populates `ModelState` and returns `Page()`.
- `DataAnnotations` on DTOs are **not used** — FluentValidation is the only validation mechanism.

### 10.6 Logging

- Use `ILogger<T>` injected via constructor everywhere.
- Log levels: `Information` for normal flow, `Warning` for business rule violations, `Error` for unexpected exceptions.
- Serilog is configured in `Program.cs` with a Console sink.
- Do **not** log sensitive data (passwords, tokens, national IDs).

---

## 11. `Program.cs` Registration Checklist

```
✅ builder.Services.AddRazorPages()
✅ builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(...))
✅ builder.Services.AddScoped<IEmployeeService, EmployeeService>()
✅ builder.Services.AddScoped<ILeaveService, LeaveService>()
✅ builder.Services.AddScoped<IAuthService, AuthService>()
✅ builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeValidator>()
✅ builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(...)
✅ builder.Services.AddAuthorization(options => { options.FallbackPolicy = RequireAuthenticatedUser })
✅ builder.Host.UseSerilog(...)

✅ app.UseHttpsRedirection()
✅ app.UseStaticFiles()
✅ app.UseRouting()
✅ app.UseAuthentication()        ← must come before UseAuthorization
✅ app.UseAuthorization()
✅ app.UseMiddleware<RoleClaimsMiddleware>()    ← runs AFTER UseAuthentication
✅ app.MapRazorPages()
✅ app.MigrateDatabase()      ← extension method: applies pending EF migrations + seeds data
✅ app.Run()
```

---

## 12. Out of Scope (Do Not Implement)

The following are explicitly excluded from this workshop. Do not implement them, even partially.

| Feature | Why Excluded |
|---|---|
| Leave balance tracking (annual quota) | Requires policy engine — adds significant complexity |
| Holiday calendar for duration calculation | External data dependency |
| Manager approval workflow (separate from Admin) | Role hierarchy complexity |
| Profile picture upload UI | Requires multipart form + storage configuration |
| Email notifications | External service dependency |
| Payroll, Performance, or Recruitment modules | Future phases only |
| Role management UI | Pre-seeded roles are sufficient for demo |
| Pagination on list pages | Not needed for demo data size |
| Unit or integration tests (written) | Stub project only — time constraint |
| Production deployment pipeline | Local dev + Docker only for workshop |

---

## 13. Workshop Build Order (Suggested Sequence)

This sequence is designed so each step produces a visible, working result.

| Step | Task | Estimated Time |
|---|---|---|
| 1 | Scaffold solution, create 3 projects, add NuGet packages | 10 min |
| 2 | Define Domain entities and enums | 10 min |
| 3 | Start Docker container (`docker compose up -d`), configure `AppDbContext` with Npgsql, run first migration | 10 min |
| 4 | Implement `IEmployeeService` + `EmployeeService` | 15 min |
| 5 | Implement `ILeaveService` + `LeaveService` (with duration logic) | 15 min |
| 6 | Implement `IAuthService` + `AuthService` (BCrypt), configure Cookie Auth in `Program.cs` | 10 min |
| 7 | Build `_Layout.cshtml`, Login page (Razor PageModel POST + `SignInAsync`) | 15 min |
| 8 | Build Employee pages (Index, Create, Detail) | 15 min |
| 9 | Build Leave pages (Index, Apply, Approve) | 15 min |
| 10 | Data seeding, end-to-end smoke test, Q&A | 10 min |
| **Total** | | **~2 hours** |

> Steps 1–3 are infrastructure. Steps 4–6 are logic. Steps 7–9 are UI. If time runs short, Step 9 (Approve page) is the lowest priority and can be skipped.

---

## 14. Definition of Done

The workshop deliverable is considered complete when:

- [ ] `docker compose up -d` starts PostgreSQL with no errors.
- [ ] `dotnet run` starts the application with no errors and applies migrations automatically.
- [ ] Admin user can log in at `/Account/Login` with `admin@hrworkshop.dev` / `Admin@1234`.
- [ ] Employee user can log in with `jane.doe@hrworkshop.dev` / `Employee@1234`.
- [ ] Admin can create a new employee record via the Create page.
- [ ] Admin can view the employee list and detail page.
- [ ] Logged-in employee can submit a leave request.
- [ ] Leave duration (working days) is correctly calculated and stored.
- [ ] Admin can approve or reject a pending leave request.
- [ ] Approved/Rejected status is reflected on the employee's Leave Index page.
- [ ] All input validation errors are displayed inline on the form with field-level messages.
- [ ] Application logs are visible in the console in structured format.