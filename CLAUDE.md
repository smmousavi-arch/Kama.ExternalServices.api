# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build "Kama.ExternalServices.API.slnx"

# Restore packages (uses internal Nexus + nuget.org)
dotnet restore --packages .nuget

# Run (from API project)
dotnet run --project src/API/Kama.ExternalService.Api

# Publish
dotnet publish --no-restore -c Dev -o out   # configs: Debug | Dev | Release | Stage

# EF Core migrations
dotnet ef migrations add <Name> --project src/Modules/BankAccountManagement/Infrastructure/...
dotnet ef database update --project ...
```

No test projects exist in this solution. Fake service implementations (e.g. `FakeShahkarService`, `FakeMagfaService`) are toggled via the `UseFakeData` flag in module config files.

## Architecture

**Modular Monolith — Connector-only direction.** The current agreed direction is that ExternalServices is a stateless integration layer in front of external providers (see [docs/architecture/external-services-architecture.md](docs/architecture/external-services-architecture.md)). New modules are **Connector Modules** and should follow **Vertical Slice Architecture** (`Features/<OperationName>/`, optional `Providers/<ProviderName>/`, optional `Shared/`). **Management modules are out of scope for now** — do not introduce them without an explicit new architecture decision.

Existing modules may not yet fully follow the target architecture. `BankAccountManagement` (Domain / Application / Infrastructure / Presentation split with EF Core persistence) is a pre-existing exception and **should not be used as the default pattern for new connector modules**.

```
src/
├── API/Kama.ExternalService.Api/     # Host, Program.cs, middleware, module wiring
├── Common/
│   ├── Kama.Domain/                            # Result<T>, Error, IEntity, domain events
│   ├── Kama.Application/                       # ICommand/IQuery, MediatR pipeline behaviors
│   ├── Kama.Infrastructure/                    # Redis cache, Dapper DbConnection, JWT, EventBus
│   ├── Kama.Presentation/                      # IEndpoint, ApiResults helpers
│   └── Kama.ExternalIntegration.Abstractions/  # Contracts for external-service invocation (CORE-001 placeholder)
└── Modules/
    ├── SabtAhval/                    # Civil registration inquiry (national register)
    ├── Shahkar/                      # Phone ↔ national-ID matching
    ├── CentralBank/                  # SHEBA account validation
    ├── BankAccountManagement/        # Existing exception — EF Core persistence; not the template for new connectors
    ├── Gomrok/                       # Customs
    └── SMS/                          # Magfa SMS provider
```

## Key Patterns

**CQRS via MediatR:** All use cases are `ICommand<TResponse>` or `IQuery<TResponse>`. Handlers implement `ICommandHandler` / `IQueryHandler` which resolve to `IRequestHandler<T, Result<TResponse>>`.

**Result pattern:** Every handler returns `Result<T>` (defined in `Kama.Domain`). Never throw for business errors — use `Result.Failure(Error)`. `Error` has a `Code`, `Description`, and `ErrorType` enum.

**Pipeline behaviors** (registered in `Kama.Application`):
1. `ExceptionHandlingPipelineBehavior` — catches unhandled exceptions
2. `RequestLoggingPipelineBehavior` — structured request/response logs
3. `ValidationPipelineBehavior` — runs FluentValidation, aggregates errors

**Endpoints:** Implement `IEndpoint` (from `Kama.Presentation`) with `MapEndpoint(IEndpointRouteBuilder)`. Endpoints are auto-discovered via reflection in `Program.cs`.

**Module registration:** Each module exposes `AddXxxModule(IServiceCollection, IConfiguration)` and optionally `AddXxxHealthChecks()`. These are called in `Program.cs`.

**Configuration:** Base `appsettings.json` + `appsettings.{Env}.json` + per-module `modules.{name}.json` files. Loaded via `AddModuleConfiguration(["sabtAhval", "shahkar", ...])` extension. Use `IOptionsMonitor<T>` for runtime-reloadable settings.

**HTTP clients:** Existing modules currently use mixed outbound patterns, including Flurl and `HttpClient` via `IHttpClientFactory`. New and migrated connectors should use the planned **ExternalIntegration Core** (see architecture document, section F). Do not add new ad-hoc outbound HTTP/SOAP plumbing unless the task explicitly requires it. Credentials are injected via `IOptionsMonitor`.

**SSL / certificate validation:** Existing code may contain global SSL bypass behavior in `Program.cs`. Do not expand it. Future work should restrict certificate validation bypass to explicit non-production configuration only; Production/Release must not silently disable certificate validation.

**Caching:** `ICacheService` wraps `IDistributedCache` (Redis, with in-memory fallback). Keys follow `{module}:{discriminator}:{id}` pattern.

**Database:** EF Core (SQL Server) for `BankAccountManagement`; Dapper via `IDbConnectionFactory` for raw queries elsewhere.

**Logging:** Serilog with Console + MongoDB sinks. Enriched with request context via `GlobalExceptionHandler` middleware.

**Health checks:** `/healthz/live` (always 200) and `/healthz/ready` (checks Redis + per-module dependencies).

## Architecture Guidance

The source of truth for architectural direction is [docs/architecture/external-services-architecture.md](docs/architecture/external-services-architecture.md). It covers:

- **connector-only architecture** (the current direction);
- **SDK Client** direction (`Kama.ExternalServices.Client.Abstractions` / `Kama.ExternalServices.Client`);
- **ExternalIntegration Core** (`Kama.ExternalIntegration.Abstractions` / `Kama.ExternalIntegration`);
- **naming convention** (legacy → English mapping for modules);
- **feature naming convention** (Verb + Object + OptionalQualifier; `Query` vs `Command`);
- **Management modules are out of scope for now.**

New modules and new technical names should follow that document; legacy module renames are explicit follow-up tasks.

## Adding a New Module

New modules must be **Connector Modules**. Do not create Management modules unless a future architecture decision explicitly approves them, and do not add business-data persistence inside a connector module.

1. Use an **English or official-acronym technical name** (e.g. `CivilRegistry`, `Shahkar`, `Ict`). See the legacy → English mapping in [docs/architecture/external-services-architecture.md](docs/architecture/external-services-architecture.md) section G.
2. Create a single class library at `src/Modules/{Name}/Kama.ExternalService.Module.{Name}/` using **vertical slice structure**:
   ```
   Features/<OperationName>/         # one folder per public operation
       <OperationName>Query.cs       # or Command.cs
       <OperationName>QueryHandler.cs
       <OperationName>QueryValidator.cs
       <OperationName>Endpoint.cs
       Shared/                       # operation-scoped DTOs, if any
   Providers/<ProviderName>/         # provider-specific clients (Gsb, ApiManagement, Fake, …)
   Shared/                           # module-wide concerns: AssemblyReference, EndpointTags, EndpointUrls, Options, Module
   ```
   Do **not** create separate `Domain` / `Application` / `Infrastructure` / `Presentation` projects for a new connector. (`BankAccountManagement` is a pre-existing exception, not a template.)
3. Reference `Kama.Domain`, `Kama.Application`, `Kama.Presentation`, and — once available — `Kama.ExternalIntegration.Abstractions`. All future outbound calls should eventually go through **ExternalIntegration Core**.
4. Add `modules.{name}.json` config file to the API project.
5. Register with `AddModuleConfiguration` and `Add{Name}Module` in `Program.cs`.
6. Implement at least one `IEndpoint` — it will be auto-mapped.
