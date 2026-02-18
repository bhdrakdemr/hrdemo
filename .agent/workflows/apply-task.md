---
description: Strict cycle for implementing a single task. Picks the next open task from JIRA, implements it, commits to Git, and closes it in JIRA.
---

# Apply Task Workflow

Follow this cycle for **every task**, one at a time. Do not start the next task until the current one is committed and closed.

---

## 1. Pick Next Task from JIRA

1. Call `getAccessibleAtlassianResources` to obtain the `cloudId`.
2. Call `searchJiraIssuesUsingJql`:
   ```
   cloudId:    <cloudId>
   jql:        "project = SCRUM AND issuetype = Task AND status = 'To Do' ORDER BY rank ASC"
   fields:     ["summary", "description", "status", "parent", "priority"]
   maxResults: 1
   ```
3. Record the `issueIdOrKey` (e.g., `SCRUM-12`), **summary**, **description**, and **parent Epic**.
4. If no tasks are returned, inform the user the backlog is empty and stop.

---

## 2. Contextualize & Validate

1. Read the task description — note the **Layer**, **Files**, **Spec**, and **Acceptance Criterion** (all defined in `docs/task-division.md`).
2. Cross-reference `docs/PRD.md` to confirm the requirement is fully specified.
3. **STOP** if the PRD or task spec is ambiguous. Clarify with the user before writing any code.
4. Confirm all tasks this one depends on are already in **Done** status.

---

## 3. Transition to In Progress

1. Call `getTransitionsForJiraIssue` with the `issueIdOrKey` to find the **In Progress** transition ID.
2. Call `transitionJiraIssue` to move the task to **In Progress**.

---

## 4. Implement

If the task involves business logic (Domain or Application layers), follow a strict **TDD (Red-Green-Refactor)** cycle:

1. **Red Phase**: Write a failing test in `tests/HRSystem.Application.Tests/` that captures the requirement. Run `dotnet test` to confirm failure.
2. **Green Phase**: Implement the minimum code required to make the test pass.
3. **Refactor Phase**: Clean up the code and ensure tests remain passing.

For UI, CSS, or configuration tasks, skip automated tests and focus on manual verification.

Work strictly within the layer and files defined in `task-division.md` for this task. Do not touch files outside the task's scope.

**Layer-specific guidance:**

- **`HRSystem.Domain`**: Pure C# classes only. No NuGet references. No EF Core attributes on entities — all model configuration belongs in `OnModelCreating`.
- **`HRSystem.Application`**: Interfaces, DTOs, FluentValidation validators, service implementations. BCrypt calls wrapped in `await Task.Run(...)`. All service methods `async Task<T>` with `CancellationToken`.
- **`HRSystem.Web`**: Razor Pages with thin PageModels. All business logic delegated to Application services. Use `asp-for`, `asp-validation-for`, `asp-page` tag helpers. Catch `DomainException` → add to `ModelState` → return `Page()`. POST handlers use PRG (redirect on success, `Page()` on failure).

**UI tasks additionally:**
- Style with Tailwind CSS v4 utility classes (CDN — no build step).
- Use Alpine.js v3 only for client-side toggle state (e.g., show/hide `ReviewerNote` input). Never use Alpine.js for form submission or server calls.
- Verify the rendered output matches the page spec in PRD Sections 8.x before marking done.

---

## 5. Verify

```bash
# Format — must produce no changes
dotnet format

# Test — all tests must pass
dotnet test

# Build — must produce 0 errors, 0 warnings
dotnet build
```

For UI tasks: run the app (`dotnet run --project src/HRSystem.Web`) and manually verify the page against its PRD acceptance criterion.

---

## 6. Commit to Git

```bash
git add -A
git commit -m "<type>(<scope>): <subject>

Resolves SCRUM-<N>"
git push origin <current-branch>
```

- **type**: `feat` | `fix` | `chore` | `docs`
- **scope**: `domain` | `app` | `auth` | `employee` | `leave` | `infra` | `web`
- **subject**: lowercase, imperative, max 72 chars (e.g., `implement ILeaveService and duration logic`)

---

## 7. Transition to Done & Add JIRA Comment

1. Call `getTransitionsForJiraIssue` → find **Done** transition ID.
2. Call `transitionJiraIssue` to move the task to **Done**.
3. Call `addCommentToJiraIssue` with:
   ```
   What was done:   <one-line summary>
   Files changed:   <list of key files>
   Build:           Passing — 0 errors, 0 warnings
   Commit:          <hash>
   ```

Final Note: After each task is finished, give the related command(s) to be able to run the system. And after that, ask the user if they want to start for the next step or not.