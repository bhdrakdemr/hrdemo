---
description: routine code hygiene and refactoring process for Razor Pages project
---

# Code Cleanup & Refactor Workflow

This workflow focuses on technical debt reduction and maintaining a "clean" codebase in the .NET 10 Razor Pages project.

## 1. Automated Cleanup

### Backend & Web (.NET)
1.  **Formatting**: Run `dotnet format`.
2.  **Build Check**: Run `dotnet build`. Treat all **Warnings** as errors and fix them.
3.  **Test Cleanliness**: Run `dotnet test` to ensure no regressions during cleanup.

## 2. Manual Refactoring

1.  **PageModel Bloat**: Ensure PageModels only handle binding and redirection. Move business logic to Application Services.
2.  **Razor Cleanliness**: 
    -   Extract repetitive HTML fragments into **Partial Views**.
    -   Use **ViewComponents** for complex self-contained UI logic.
3.  **Hardcoded Values**: Move strings, configurations, and magic numbers to `appsettings.json` or constants in the Application layer.
4.  **Alpine.js/JS**: Ensure inline scripts are minimal. Move complex logic to dedicated `.js` files in `wwwroot/js`.

## 3. Import Optimization

1.  **C#**: Remove unused `using` statements (standard in `dotnet format`).
2.  **Razor**: Organize `@using` statements in `_ViewImports.cshtml`.

## 4. Resource Check

1.  **NuGet**: Remove unused packages from `.csproj` files.
2.  **Static Assets**: Cleanup unused CSS, JS, or image files in `wwwroot`.
