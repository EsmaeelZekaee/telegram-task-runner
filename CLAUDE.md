# CLAUDE.md

## Project Overview

This project is a simple Todo application written in C# as a console application.

The goal is to demonstrate clean, maintainable C# code without unnecessary complexity.

The application should allow users to:

* Create a todo
* List todos
* Mark a todo as completed
* Delete a todo
* Exit the application

## Technology

* C#
* .NET 10
* Console Application
* No external NuGet packages unless explicitly required
* Nullable Reference Types enabled
* Implicit Usings enabled

## Architecture

Keep the architecture simple.

Recommended structure:

```text
TodoApp/
├── Program.cs
├── Models/
│   └── TodoItem.cs
├── Services/
│   └── TodoService.cs
└── TodoApp.csproj
```

Do not introduce unnecessary layers such as repositories, controllers, DTOs, CQRS, MediatR, dependency injection containers, or databases.

The application should remain easy to understand for a beginner/intermediate C# developer.

## Coding Rules

### General

* Write clean, readable C#.
* Prefer simple solutions over clever solutions.
* Follow standard C# naming conventions.
* Use PascalCase for classes, methods, properties, and public members.
* Use camelCase for local variables and parameters.
* Keep methods small and focused.
* Avoid duplicated code.
* Avoid unnecessary abstractions.
* Do not use global state unless there is a strong reason.
* Do not add comments that merely explain obvious code.

### Nullability

Nullable Reference Types must remain enabled.

Avoid using the null-forgiving operator (`!`) unless absolutely necessary.

Handle possible null values explicitly.

### Models

The `TodoItem` model should contain at minimum:

* `Id`
* `Title`
* `IsCompleted`

Use appropriate types.

IDs should be unique within the application.

### Services

Business logic should live in `TodoService`.

`Program.cs` should primarily handle:

* Console input
* Console output
* Application flow/menu

It should not contain all business logic.

## User Interface

The console application should provide a simple menu similar to:

```text
===== TODO APP =====

1. Add Todo
2. List Todos
3. Complete Todo
4. Delete Todo
5. Exit

Select an option:
```

The application should validate user input and avoid crashing because of invalid input.

For example:

* Empty todo titles should not be accepted.
* Invalid menu selections should show a friendly error.
* Completing or deleting a non-existing Todo should show a friendly message.
* Invalid IDs should be handled gracefully.

## Data Storage

For the initial version, store todos in memory.

Do not introduce a database or file persistence unless explicitly requested.

Todos will be lost when the application exits.

## Error Handling

The application should be resilient to normal user mistakes.

Do not use broad exception handling as a replacement for input validation.

Use exceptions only when appropriate.

User-facing error messages should be clear and concise.

## Testing

If tests are requested, create a separate test project using xUnit.

Focus tests on `TodoService`.

At minimum, test:

* Adding a todo
* Listing todos
* Completing a todo
* Deleting a todo
* Handling a non-existing todo
* Rejecting invalid todo titles

Do not add tests for trivial console rendering unless specifically requested.

## Dependencies

Before adding a NuGet package, ask whether it is actually necessary.

Prefer the .NET standard library.

Do not introduce frameworks or libraries just to solve simple problems.

## Git

Use small, meaningful commits when explicitly asked to commit.

Commit messages should follow this style:

```text
feat: add todo creation
feat: implement todo completion
fix: handle invalid todo id
refactor: simplify todo service
test: add todo service tests
```

Do not commit secrets, credentials, local configuration, build artifacts, or IDE-specific files.

## Build and Validation

Before considering a task complete, run:

```bash
dotnet build
```

If tests exist, also run:

```bash
dotnet test
```

Fix build errors before finishing the task.

## Claude Code Behavior

When working on this project:

1. First inspect the existing project structure.
2. Read relevant source files before modifying them.
3. Prefer modifying existing code over creating unnecessary new files.
4. Keep changes focused on the requested task.
5. Do not rewrite unrelated code.
6. Do not add unnecessary dependencies.
7. After making changes, build the project.
8. Run tests when they exist.
9. Report what was changed and whether build/tests succeeded.

## Scope

This is intentionally a small console application.

Do not over-engineer it.

The primary goals are:

* Correctness
* Readability
* Maintainability
* Simple C# design
* Good user experience in the console
