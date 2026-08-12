# Contributing to TodoApp

Thanks for your interest in contributing! This project is intentionally small and simple, and contributions should match that spirit.

## Getting Started

1. Fork the repository.
2. Create a feature branch from `main`.
3. Make your changes.
4. Build and test locally (see below).
5. Open a pull request.

## Development Setup

* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* No external NuGet packages are required.

## Building and Testing

Run the build before considering a change complete:

```bash
dotnet build
```

If tests exist, run them as well:

```bash
dotnet test
```

Fix any build errors or test failures before submitting your changes.

## Coding Guidelines

Follow the conventions described in `CLAUDE.md`:

* Keep the architecture simple — no unnecessary layers, abstractions, or dependencies.
* Write clean, readable C# that follows standard naming conventions.
* Handle nullability explicitly; Nullable Reference Types must remain enabled.
* Prefer input validation over broad exception handling.
* Add comments only when they explain non-obvious code.
* Do not introduce frameworks or NuGet packages unless they are clearly necessary.

## Committing Changes

* Use small, meaningful commits.
* Follow the conventional commit style:

  ```text
  feat: add todo creation
  fix: handle invalid todo id
  refactor: simplify todo service
  test: add todo service tests
  ```

* Do not commit secrets, credentials, local configuration, build artifacts, or IDE-specific files.

## Pull Request Checklist

* [ ] Changes are focused on a single concern.
* [ ] `dotnet build` succeeds.
* [ ] `dotnet test` passes (when tests exist).
* [ ] No unnecessary files or dependencies are added.
