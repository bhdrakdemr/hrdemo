---
description: Translates the PRD into ordered development tasks for the HR System workshop. Each task maps to a concrete file, layer, and acceptance criterion.
---

# Task Division Workflow

This workflow breaks the PRD into executable tasks organized into 4 Epics. Tasks are ordered so each one builds on the previous — no task requires code that hasn't been written yet.

---

## 1. Inputs

Before dividing tasks, confirm the following are read and understood:

- `docs/PRD.md` — functional requirements, entity definitions, page specs, Definition of Done.
- `docs/rules.md` — tech stack constraints, naming conventions, layer responsibilities.
- `docs/setup.md` — project skeleton and folder structure already in place.

---

## 2. Epics

| Epic | Focus | Depends On |
|---|---|---|
| **E1 — Foundation** | Solution scaffold, database, shared infrastructure | Nothing |
| **E2 — Auth** | Cookie login, BCrypt, claims middleware | E1 |
| **E3 — Employee Management** | Employee entity, service, and pages | E1, E2 |
| **E4 — Leave Management** | Leave entity, service, and pages | E1, E2, E3 |

---

## 3. Tasks

### Epic 1 — Foundation
> Goal: A compiling solution with a running PostgreSQL container, a working `AppDbContext`, and a shared layout. No business logic yet.

---

**`chore(init): scaffold solution and project structure`**
- Layer: Solution root
- Actions: Run all `dotnet new`, `dotnet sln add`, `dotnet add reference`, and `dotnet add package` commands from `setup.md` Steps 3–4. Creates `HRSystem.sln`, all 4 `.csproj` files, and `docker-compose.yml`.
- Acceptance: `dotnet build` passes with 0 errors. `docker compose up -d` starts `hrsystem_db`.

---

**`feat(domain): define shared DomainException`**
- Layer: `HRSystem.Domain`
- File: `Exceptions/DomainException.cs` — inherits `Exception`, single `string message` constructor. No external dependencies.
- Acceptance: Compiles. Zero NuGet references on the project.

---

**`feat(infra): configure AppDbContext and connection string`**
- Layer: `HRSystem.Web`
- Files: `Data/AppDbContext.cs`, `appsettings.json`, `Program.cs`
- Spec: `AppDbContext` uses primary constructor. `DbSet<Employee>` and `DbSet<LeaveRequest>` declared (entity stubs acceptable). `UseNpgsql` registered with `"DefaultConnection"`. Connection string: `Host=localhost;Port=5432;Database=hrsystem;Username=hrsystem_user;Password=hrsystem_pass`.
- Acceptance: `dotnet build` passes. No runtime connection errors.

---

**`feat(web): implement shared layout and placeholder navbar`**
- Layer: `HRSystem.Web`
- Files: `Pages/Shared/_Layout.cshtml`, `_NavBar.cshtml` (placeholder), `_ValidationSummary.cshtml`
- Spec: `_Layout.cshtml` loads Tailwind CSS v4 CDN and Alpine.js v3 CDN, renders `_NavBar` partial and `@RenderBody()`. `_ValidationSummary.cshtml` wraps `asp-validation-summary="ModelOnly"` in a styled red alert div. Full nav implemented in E2.
- Acceptance: Any page renders the layout without console errors.

---

### Epic 2 — Auth
> Goal: Working login/logout. Seed users exist. Role-based page protection is active.

---

**`feat(domain): define Employee entity and enums`**
- Layer: `HRSystem.Domain`
- Files: `Entities/Employee.cs`, `Enums/EmploymentType.cs`, `Enums/LeaveType.cs`, `Enums/LeaveStatus.cs`
- Spec: Fields exactly per PRD Section 4.1. Includes `PasswordHash` and `Role`. No EF Core attributes — all configuration in `OnModelCreating`.
- Acceptance: Compiles with zero warnings. No NuGet dependencies.

---

**`feat(infra): configure EF Core model and run InitialCreate migration`**
- Layer: `HRSystem.Web`
- File: `Data/AppDbContext.cs` — full `OnModelCreating` per PRD Section 6.4.
- Commands:
  ```bash
  dotnet ef migrations add InitialCreate --project src/HRSystem.Web
  dotnet ef database update --project src/HRSystem.Web
  ```
- Acceptance: `docker exec -it hrsystem_db psql -U hrsystem_user -d hrsystem -c "\dt"` lists `Employees`, `LeaveRequests`, `__EFMigrationsHistory`.

---

**`feat(app): implement IAuthService and AuthService`**
- Layer: `HRSystem.Application`
- Files: `Interfaces/IAuthService.cs`, `Services/AuthService.cs`
- Spec: `IAuthService` exposes `Task<Employee?> ValidateCredentialsAsync(string email, string password, CancellationToken ct)`. `AuthService` looks up employee by email, verifies via `await Task.Run(() => BCrypt.Verify(password, hash))`. Returns `null` on failure — never throws for invalid credentials.
- Acceptance: Registered in `Program.cs` as `AddScoped<IAuthService, AuthService>()`.

---

**`feat(infra): implement data seeding`**
- Layer: `HRSystem.Web`
- Files: `Data/DatabaseSeeder.cs`, `Data/DatabaseExtensions.cs` (`app.MigrateDatabase()` extension)
- Spec: `MigrateDatabase()` applies pending migrations then calls `SeedAsync()`. Seeder guards with `if (!await context.Employees.AnyAsync())`. Seeds Admin (`admin@hrworkshop.dev` / `Admin@1234`) and Employee (`jane.doe@hrworkshop.dev` / `Employee@1234`) per PRD Section 9. BCrypt work factor: 11.
- Acceptance: Both rows present after first `dotnet run`. Seeder is a no-op on subsequent runs.

---

**`feat(web): configure Cookie Auth, authorization policy, and RoleClaimsMiddleware`**
- Layer: `HRSystem.Web`
- Files: `Program.cs`, `Middleware/RoleClaimsMiddleware.cs`
- Spec: Cookie auth per PRD Section 7.5 (8h expiry, sliding). Fallback policy requires authenticated user. `RoleClaimsMiddleware` parses `ClaimTypes.NameIdentifier` → `Guid` and sets `HttpContext.Items["EmployeeId"]`; runs after `UseAuthorization()`. Uncomment `app.MigrateDatabase()`.
- Acceptance: Any unauthenticated request redirects to `/Account/Login`. `HttpContext.Items["EmployeeId"]` is a non-null `Guid` after login.

---

**`feat(web): build Login/Logout pages and full NavBar`**
- Layer: `HRSystem.Web`
- Files: `Pages/Account/Login.cshtml(.cs)`, `Logout.cshtml.cs`, `Pages/Shared/_NavBar.cshtml`
- Spec:
  - Login: `[AllowAnonymous]`. POST calls `IAuthService.ValidateCredentialsAsync`. On success, `SignInAsync` with claims per PRD Section 7.2, redirect to `/Employees`. On failure, add `"Invalid email or password."` to `ModelState[""]`.
  - Logout: POST calls `SignOutAsync`, redirects to `/Account/Login`.
  - NavBar: "Employees" and "Approve Leave" visible to `Admin` only. "My Leave" visible to all authenticated users. Logout is a POST form (not a link).
- Acceptance: Admin logs in with `admin@hrworkshop.dev` / `Admin@1234`. Correct links shown per role.

---

### Epic 3 — Employee Management
> Goal: Admin can create, list, view, and deactivate employee records.

---

**`feat(app): implement IEmployeeService, DTOs, and CreateEmployeeValidator`**
- Layer: `HRSystem.Application`
- Files: `Interfaces/IEmployeeService.cs`, `DTOs/EmployeeDto.cs`, `DTOs/CreateEmployeeRequest.cs`, `Validators/CreateEmployeeValidator.cs`, `Services/EmployeeService.cs`
- Spec: Interface per PRD Section 5.2. DTOs per PRD Section 5.1. `CreateAsync` hashes password (BCrypt, factor 11), throws `DomainException` on duplicate email, sets `CreatedAt`/`UpdatedAt` to `DateTime.UtcNow`. `DeactivateAsync` sets `IsActive = false`, updates `UpdatedAt`, returns `false` if not found.
- Acceptance: Registered in `Program.cs`. Validators registered via `AddValidatorsFromAssemblyContaining<CreateEmployeeValidator>()`.

---

**`feat(web): build Employee Index, Create, and Detail pages`**
- Layer: `HRSystem.Web`
- Files: `Pages/Employees/Index.cshtml(.cs)`, `Create.cshtml(.cs)`, `Detail.cshtml(.cs)`
- Spec: All three `[Authorize(Roles = "Admin")]`, per PRD Sections 8.3–8.5.
  - **Index**: table with Full Name | Department | Job Title | Employment Type | Joined | Status | Actions. Deactivate is a POST form. TempData success message on redirect.
  - **Create**: all fields via `asp-for`. `EmploymentType` and `Role` as `<select>`. On success, TempData + redirect to Index. On failure, re-render with errors.
  - **Detail**: read-only labeled values. Profile picture or gray initials avatar. "Back to List" link. Returns `NotFound()` for invalid `id`.
- Acceptance: Admin can create an employee, see them in the list, open their detail, and deactivate them. Duplicate email shows inline error.

---

### Epic 4 — Leave Management
> Goal: Employees can submit leave requests. Admins can approve or reject them.

---

**`feat(domain): define LeaveRequest entity and run migration`**
- Layer: `HRSystem.Domain` + `HRSystem.Web`
- File: `Entities/LeaveRequest.cs` — fields per PRD Section 4.2, navigation property `Employee`, no EF Core attributes. Add to `OnModelCreating` per PRD Section 6.4.
- Commands:
  ```bash
  dotnet ef migrations add AddLeaveRequests --project src/HRSystem.Web
  dotnet ef database update --project src/HRSystem.Web
  ```
- Acceptance: `LeaveRequests` table exists with all columns and FK to `Employees`.

---

**`feat(app): implement ILeaveService, DTOs, and CreateLeaveRequestValidator`**
- Layer: `HRSystem.Application`
- Files: `Interfaces/ILeaveService.cs`, `DTOs/LeaveRequestDto.cs`, `DTOs/CreateLeaveRequest.cs`, `DTOs/UpdateLeaveStatusRequest.cs`, `Validators/CreateLeaveRequestValidator.cs`, `Services/LeaveService.cs`
- Spec: Interface per PRD Section 5.2. `CreateAsync` calculates `DurationDays` (calendar days inclusive, excluding weekends — no holidays, per PRD Section 5.3). Throws `DomainException` if `EndDate < StartDate`. Sets `Status = Pending`, `CreatedAt`/`UpdatedAt` to `DateTime.UtcNow`. `UpdateStatusAsync` rejects `Pending` as a target status, updates `Status`, `ReviewerNote`, `UpdatedAt`, throws `DomainException` if not found.
- Acceptance: Registered in `Program.cs`. Duration logic is a pure private method with no DB dependency.

---

**`feat(web): build Leave Index, Apply, and Approve pages`**
- Layer: `HRSystem.Web`
- Files: `Pages/Leave/Index.cshtml(.cs)`, `Apply.cshtml(.cs)`, `Approve.cshtml(.cs)`
- Spec: Per PRD Sections 8.6–8.8.
  - **Index** (all authenticated): resolves `EmployeeId` from `HttpContext.Items`. Status badges: Pending = yellow, Approved = green, Rejected = red.
  - **Apply** (all authenticated): `LeaveType` dropdown, `Reason` textarea. Resolves `EmployeeId` from `HttpContext.Items`. Redirects to Index on success.
  - **Approve** (`Admin` only): lists all pending requests. Each row has Approve and Reject POST forms. Alpine.js `x-show` toggles optional `ReviewerNote` input. PRG redirect on success.
- Acceptance: Employee sees only their own requests. Admin can approve/reject and the status change is immediately visible on the employee's Index page.

---

## 4. Review Checklist

- [ ] No Firebase, Firestore, SQLite, or JWT references anywhere in the codebase.
- [ ] All services registered in `Program.cs` via `AddScoped<IInterface, Implementation>()`.
- [ ] All entities configured in `OnModelCreating` — no EF Core attributes on domain entities.
- [ ] FluentValidation is the only DTO validation mechanism. `DataAnnotations` only on PageModel `Input` properties.
- [ ] All I/O methods are `async Task<T>`. No `.Result` or `.Wait()` calls. `CancellationToken` passed through every service signature.
- [ ] BCrypt calls wrapped in `Task.Run(...)`.
- [ ] All PageModels catch `DomainException`, add to `ModelState`, return `Page()`.
- [ ] Anti-forgery tokens on all POST forms (Razor Pages default — confirm not disabled).
- [ ] PRD Section 14 Definition of Done passes end-to-end.