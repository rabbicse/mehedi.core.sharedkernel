# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Mehedi.Core.SharedKernel** is a reusable NuGet package providing base classes and interfaces for Domain-Driven Design (DDD) in .NET. It publishes **one multi-targeted package** (`Mehedi.Core.SharedKernel`, `net8.0;net10.0`) to nuget.org on tag push. The `.nupkg` contains `lib/net8.0` and `lib/net10.0`; NuGet selects the right build for the consumer. (The former `Mehedi.Core.SharedKernel.Net10` package is deprecated, as of v2.0.)

The solution file is `Mehedi.Core.SharedKernel.slnx` (`.slnx` format, requires .NET 9+ SDK or VS 2022 17.10+).

## Commands

### Build
```powershell
dotnet build Mehedi.Core.SharedKernel.slnx
```

### Run all tests
```powershell
dotnet test Mehedi.Core.SharedKernel.slnx
```

### Run a single test file
```powershell
dotnet test --filter "FullyQualifiedName~BaseDomainEvent_Test"
```

### Run tests with coverage
```powershell
dotnet test Mehedi.Core.SharedKernel.slnx --collect:"XPlat Code Coverage"
```

### Pack NuGet package locally
```powershell
dotnet pack src/Mehedi.Core.SharedKernel/Mehedi.Core.SharedKernel.csproj --configuration Release
```

## Architecture

Source lives in a single project, `src/Mehedi.Core.SharedKernel/`, which inherits `<TargetFrameworks>net8.0;net10.0</TargetFrameworks>` from `Directory.Build.props`. Use `#if NET9_0_OR_GREATER` (or `NET10_0_OR_GREATER`) for TFM-specific APIs.

Test projects in `tests/` are also multi-targeted and use a plain `<ProjectReference>` to the library; each TFM tests the matching build.

### Core Abstractions

**Entity layer:**
- `IEntity` / `IEntity<TKey>` — marker interfaces for entities
- `BaseEntity` / `BaseEntity<TKey>` — abstract base with domain event collection; subclasses must implement `GenerateNewId()`
- `IAggregateRoot` — exposes `DomainEvents` / `ClearDomainEvents()`; aggregate roots implement this alongside `BaseEntity<TKey>`

**Domain Events:**
- `IDomainEvent` — plain marker interface; no mediator dependency (v2.0)
- `BaseDomainEvent` — abstract `record` with `string aggregateId`, `messageType`, and `OccurredOn` (UTC via `TimeProvider`)

**Value Objects:**
- `ValueObject` — abstract base; subclasses implement `GetEqualityComponents()` to define equality by value rather than identity

**Rich Enumerations:**
- `Enumerations` — replaces C# enums with class-based enums supporting `GetAll<T>()`, `FromValue<T>()`, `FromDisplayName<T>()`; reflection results are cached

**Repository contracts:**
- `ICommandRepository<TEntity, TKey>` — write-side: Add, Update, Delete, GetByIdAsync (nullable), GetAsync; all methods take `CancellationToken`
- `IQueryRepository<TQueryModel, TKey>` — read-side returning `PagedResult<T>` with `CancellationToken`
- `PagedResult<T>` — wraps `Total` (long) and `Items` (IReadOnlyList); use `PagedResult.Empty<T>()` factory
- `IUnitOfWork` — `SaveChangesAsync(CancellationToken)`

**net10.0-only:**
- `BaseEntity.AddDomainEvents(params ReadOnlySpan<IDomainEvent>)` — batch add; compiled only under `#if NET9_0_OR_GREATER`

### Code Quality Rules

The build enforces strict quality gates — violations are treated as errors:
- Nullable reference types are enabled
- `AnalysisMode` is set to `All` (all Roslyn analyzers active)
- SonarAnalyzer.CSharp is included and runs on every build
- `EnforceCodeStyleInBuild` is enabled

Do not suppress warnings with `#pragma warning disable` in production code. In test code, existing suppressions for `CA1515` and `CA1707` are acceptable.

### Package Version

Version defaults to `0.0.0-local` in the source project. CI injects the real version via `-p:Version=$TAG` at pack time. To release:

```bash
git tag v2.1.0 && git push --tags        # stable → Mehedi.Core.SharedKernel 2.1.0
git tag v2.2.0-rc.1 && git push --tags   # pre-release
```

Package version = tag version (without the `v`). NuGet already has versions up to 1.0.7 (tag v2.0.0 exists but never published: expired API key). Do not manually set version numbers in `.csproj` files.

### Central Package Management

All NuGet package versions are declared in `Directory.Packages.props` at the root. Do not add `Version=` attributes to `<PackageReference>` elements inside `.csproj` files — they are managed centrally.
