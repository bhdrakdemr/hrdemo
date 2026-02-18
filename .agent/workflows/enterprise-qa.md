---
description: enterprise-grade quality assurance and architecture review for Razor Pages
---

# Enterprise QA & Review Workflow

This workflow simulates a senior architect review to ensure enterprise-grade quality, security, and scalability for the HR App.

## 1. Architecture Compliance

### Structure
1.  **Layer Separation**: Ensure `src/Web` does not contain business logic. Logic must reside in `src/Application`.
2.  **Dependency Injection**: Verify all services are registered in `Program.cs` with appropriate lifetime (`Scoped` vs `Singleton`).
3.  **DTOs/ViewModels**: Verify Domain Entities are NEVER returned directly to the Razor view. Always map to ViewModels or DTOs.

### Razor Pages
1.  **Tag Helpers**: Verify consistent use of `asp-for`, `asp-page`, and `asp-validation-for`.
2.  **Partial Views**: Ensure UI fragments (modals, rows, cards) are extracted into Partial Views for reusability.

## 2. Security Audit

1.  **Authentication**: Verify all protected pages have `[Authorize]` at the PageModel level.
2.  **CSRF**: Confirm `ValidateAntiForgeryToken` is active (default for Razor Pages POST actions).
3.  **Role Checks**: Verify sensitive actions (e.g., Approve Leave) have `[Authorize(Roles = "Admin")]` or equivalent logic.
4.  **Input Validation**: Ensure `DataAnnotations` or `FluentValidation` exist for all PageModel properties.
5.  **Output Encoding**: Ensure no use of `@Html.Raw()` unless strictly necessary and sanitized (XSS prevention).

## 3. Performance & Optimization

1.  **Database**:
    -   Verify `Async` methods are used for all DB calls (`ToListAsync`, `SaveChangesAsync`).
    -   Check for **N+1 problems** in EF Core queries (proper use of `.Include()`).
    -   Use `AsNoTracking()` for read-only pages.
2.  **Client-Side**:
    -   Minimize heavy JS libraries. Prefer Alpine.js or vanilla JS.
    -   Ensure images are optimized and handled via Firebase Storage URL best practices.

## 4. Error Handling

1.  **Global Handler**: Standardized error page (e.g., `Pages/Error.cshtml`) and Status Code Pages enabled in `Program.cs`.
2.  **UI Feedback**: Use `TempData` or `Toast` notifications for user feedback on POST actions.

## 5. Final Report
Generate a brief report:
-   **Critical**: Security holes, blocking bugs.
-   **Warnings**: Performance risks, chaotic code style.
-   **Suggestions**: Naming improvements, comment clarity.
