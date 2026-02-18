---
description: process for updating and maintaining documentation in the Razor Pages project
---

# Documentation Writer Workflow

This workflow ensures the codebase is maintainable and accessible to developers by maintaining high-quality internal and external documentation.

## 1. Codebase Scan
1.  Identify new PageModels, Application Services, or Domain Entities added recently.
2.  Check for public methods and complex logic lacking documentation.

## 2. Documentation Standards

### Backend & Core (.NET)
1.  **XML Comments**:
    -   Use `///` summaries for Application Services, Repositories, and complex Domain logic.
    -   Describe parameters (`<param>`) and return values (`<returns>`).
2.  **Architecture**: Keep the `docs/Architecture.md` (if exists) or PRD updated with any changes to the layer interaction or data flow.

### Web (Razor & JS)
1.  **PageModels**: Document the purpose of `OnGet`, `OnPost`, and custom handlers if they involve non-trivial logic.
2.  **Alpine.js / JavaScript**: use inline comments to explain client-side state transitions or HTMX interactions.
3.  **Partials**: Add a brief comment at the top of Partial Views explaining their role and expected model.

## 3. Update Project Docs
1.  **PRD.md**: Update if scope changed or new requirements were added.
2.  **User Manual**: If applicable, update any documents related to how the features work.

## 4. Verification
1.  **Backend**: Verify XML comments are generated (if enabled in project file) and readable in the IDE.
2.  **Razor**: Check that the code remains readable despite comments; prioritize clean code over verbose comments.
