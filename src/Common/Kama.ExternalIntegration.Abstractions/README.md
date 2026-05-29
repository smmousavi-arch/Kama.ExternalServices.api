# Kama.ExternalIntegration.Abstractions

Contracts and primitives for invoking external services from Connector modules.

## Scope

- This project contains **abstractions only** — interfaces, value types, enums, and contract DTOs.
- It must **not** contain infrastructure implementation (no HTTP clients, no Serilog enrichers, no Polly policies, no DI wiring).
- It must **not** depend on Connector modules or Management modules. Dependencies should be limited to BCL types and, where unavoidable, very narrow contract packages.
- Connector modules and the future `Kama.ExternalIntegration` implementation project will reference this assembly.

## Primitive call contracts (CORE-002)

Dependency-free primitives that describe an outbound call and its outcome. Not yet consumed by any connector — migration is a separate task.

- [`ExternalCallKind`](ExternalCallKind.cs) — `Query` / `Command` / `Notification` / `Diagnostic`. Drives logging detail, idempotency expectations, retry decisions.
- [`ExternalErrorType`](ExternalErrorType.cs) — normalized error vocabulary: `None`, `Timeout`, `NetworkError`, `AuthenticationFailed`, `AuthorizationFailed`, `RateLimited`, `InvalidRequest`, `ProviderUnavailable`, `ProviderRejected`, `NotFound`, `Conflict`, `SerializationError`, `Unknown`.
- [`ExternalCallContext`](ExternalCallContext.cs) — per-call ambient context: service / operation / provider / call-kind / correlation id (required), trace id, idempotency key, caller module/user, request/response snapshot flags, and a non-null `Tags` dictionary.
- [`ExternalCallResult<T>`](ExternalCallResult.cs) — standardized outbound-call envelope with `Success(...)` and `Failure(...)` static factories. Carries data, normalized error, HTTP and provider status codes, duration, attempt count, invocation id, `IsTimeout`, `IsRetryable`.
- [`ExternalCallTagNames`](ExternalCallTagNames.cs) — canonical tag/key constants for logs / traces / metrics.

## Operational invocation logging contracts (CORE-003)

Sink-agnostic contracts for recording every outbound call. **No persistence implementation exists yet** — Serilog, MongoDB, SQL, or OTel backends will be added in later tasks.

- [`Logging/ExternalInvocationStatus`](Logging/ExternalInvocationStatus.cs) — lifecycle/outcome status: `Started`, `Succeeded`, `Failed`, `Cancelled`, `Timeout`, `Unknown`.
- [`Logging/ExternalInvocationSnapshot`](Logging/ExternalInvocationSnapshot.cs) — masked/encrypted request or response snapshot (content type, optional body, hash, masking and encryption flags, original size).
- [`Logging/ExternalInvocationLogEntry`](Logging/ExternalInvocationLogEntry.cs) — one operational invocation log record. Carries identity (required ctor: invocation id, service, operation, provider, call kind, status, correlation id, started-at), lifecycle timestamps, technical metadata (HTTP / provider codes, error normalization), optional request/response snapshots, request hash, and a non-null `Tags` dictionary. Storage-agnostic — carries no EF Core / MongoDB attributes or table names.
- [`Logging/IExternalInvocationLogger`](Logging/IExternalInvocationLogger.cs) — write-only contract with `LogStartedAsync` and `LogCompletedAsync`. No querying or business search methods.
- [`Logging/IExternalInvocationIdGenerator`](Logging/IExternalInvocationIdGenerator.cs) — produces stable invocation ids; decouples the core from any specific id strategy.

## Planned contents (later tasks)

- `IExternalCallInvoker` — single entry point used by connectors.
- Sensitive-data masking contracts.
- Request hashing contracts.
- Concrete logger implementations (Serilog, MongoDB, SQL, OTel, composite).

For the broader architecture context, see [`docs/architecture/external-services-architecture.md`](../../../docs/architecture/external-services-architecture.md), section **F. ExternalIntegration Core**.
