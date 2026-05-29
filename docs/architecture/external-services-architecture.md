# External Services Architecture

**Status:** Accepted direction — documentation-only, no code changes implied.
**Scope:** Kama.ExternalServices solution (`Kama.ExternalServices.API.slnx`).
**Last updated:** 2026-05-28.

This document records the agreed architectural direction for the External Services solution so future work has a single reference. It is intentionally lightweight: it does not mandate immediate refactors, and it does not change current behavior, routes, project names, or namespaces. Future renames and new projects will be tracked as explicit follow-up tasks (see section I).

The current solution is a modular monolith hosting one or more provider integrations per module (see `src/Modules/*` in `Kama.ExternalServices.API.slnx`). The patterns below describe how new modules and new projects should be structured going forward.

---

## A. Current Scope

**The current direction is Connector-only.** ExternalServices API is a stateless integration layer in front of external providers (Civil Registry, Shahkar, PostalCode, Central Bank, SMS, etc.). It does not own business data and does not maintain business-level caches or histories.

### ExternalServices API currently owns

- External provider invocation (SOAP, REST, gateway APIs).
- Connector modules (one per integrated provider).
- Operational invocation logging — every external call is recorded with correlation id, provider, operation, duration, outcome, masked payload hash.
- Retry / timeout / resiliency policies for outbound calls.
- Provider error normalization (mapping provider-specific error codes/messages into a small, standardized error vocabulary).
- Technical observability — traces, metrics, structured logs for the outbound call.
- SDK contracts and SDK client direction (see section E).
- Sensitive data masking and request hashing applied at the logging boundary.

### ExternalServices API currently does NOT own

- Business data received from external providers.
- Long-term business cache of provider responses.
- Read-through business data management.
- Freshness policy for business data.
- Business history / reports based on provider responses.
- **Management modules.** (See section C.)

### Consumer APIs own

- Stored business copies of external service responses (the consumer decides what to persist and for how long).
- Business-specific cache / read-through decisions.
- Freshness policy (when to refresh from the provider).
- Context-specific reports built on top of stored data.
- Workflow-specific interpretation of external data (one consumer may interpret a "death-status = excepted" result differently from another).

---

## B. Connector Modules

Connector Modules are the **primary and currently the only** module type in scope. Each integrated provider gets its own connector module.

Connector modules:

- Are used **only** for calling external web services.
- Follow **Vertical Slice Architecture**: one folder per operation under `Features/<OperationName>/`.
- **Do not own business data.** No database, no persistent aggregates, no read models. Short-lived idempotent response caching with an explicit TTL is the only permitted form of storage, and only where it benefits the connector itself (e.g. token caches).
- Call external providers **through the shared ExternalIntegration Core** (see section F) rather than hand-rolling `HttpClient`/Flurl setup, retry policies, masking, etc.
- **Record operational invocation logs** for every outbound call (provided by ExternalIntegration Core).
- Handle provider mapping (DTO ↔ domain), timeout, retry, resiliency, error normalization to `Result<T>` / `Error`, and technical observability.
- **May expose direct endpoints** for controlled scenarios such as diagnostics, debugging, operational testing, or forcing a fresh inquiry from the original provider.
- **Must not implement business cache or read-through policies.** That responsibility belongs to the consumer.

### Example future names

(No immediate rename — see section G.)

- `Kama.ExternalService.Module.CivilRegistry`
- `Kama.ExternalService.Module.Shahkar`
- `Kama.ExternalService.Module.PostalCode`
- `Kama.ExternalService.Module.SmsConnector`
- `Kama.ExternalService.Module.CentralBank`
- `Kama.ExternalService.Module.MinistryOfScience`

---

## C. Management Modules Are Out of Scope

Management modules — i.e. modules that own stored copies of external data, freshness policies, read-through caches, business history tables, and admin endpoints — **were considered but are not part of the current implementation direction.**

Specifically:

- **No new Management modules should be created in current tasks.**
- **Existing modules should not be split into Connector + Management now.** The current `BankAccountManagement` module is an existing exception and remains untouched; it is not a precedent for new work.
- **Business data storage belongs to consumer APIs** unless a future architecture decision changes this.
- If central management is later required, it must be added through an **explicit architecture decision** and **isolated implementation tasks** — not introduced ad hoc.

### Currently out-of-scope names (do not create these now)

- `Kama.ExternalService.Module.CivilRegistryManagement`
- `Kama.ExternalService.Module.ShahkarManagement`
- `Kama.ExternalService.Module.PostalCodeManagement`
- `Kama.ExternalService.Module.SmsManagement`

---

## D. Data Ownership Rule

Given the connector-only direction, the data ownership boundary is sharp and easy to enforce.

### ExternalServices API stores

- **Operational invocation logs** (one record per outbound call).
- **Technical call metadata** — correlation id, trace id, provider id, operation, attempt count, latency, outcome, downstream code.
- **Masked / encrypted request and response snapshots** if needed for audit. Snapshots are stored with sensitive fields masked according to the masking policy defined by ExternalIntegration Core.
- **Provider status, error code, duration, retry count, correlation id, trace id.**

### ExternalServices API does NOT store

- Business-owned copies of person identity data.
- Business-owned mobile-ownership results.
- Business-owned address data.
- Business-owned bank account validation results.
- Business-level cache or history tables of any kind.

### Consumer APIs may store

- The external response, or a mapped subset of it, in their own schema.
- Their own validation result (e.g. "we accepted this Sheba in our workflow on date X").
- Their own history of calls and outcomes for their business needs.
- Their own cache and freshness metadata (TTL, last-checked timestamp, source policy).

Operational logs in ExternalServices API are for **observability and audit**, not for serving as a business datastore. A consumer should not query the operational log to "look up the person's name from last month" — that data belongs in the consumer's own store.

---

## E. SDK Client

A client SDK will be created so other Kama APIs can consume ExternalServices API without coupling to its internal module structure.

The SDK:

- **Must call `Kama.ExternalService.Api`**, not external providers directly.
- **Must hide internal module structure**: consumers should depend on `IPersonIdentityClient` (or similar), not on a module-specific routing detail.
- **Provides typed clients per service** (`ICivilRegistryClient`, `IShahkarClient`, `IPostalCodeClient`, `ISmsClient`, …) plus a single registration extension such as `AddKamaExternalServicesClient(...)`.
- **Supports correlation id** propagation end-to-end.
- **Supports idempotency key** for command-like operations such as `SendSms`.
- **Supports timeout** configuration per call and globally.
- **Supports authentication headers** (bearer / JWT / internal service tokens).
- **Maps HTTP/API errors** to a standard client-side result/error model that mirrors the host's `Result<T>` / `Error` shape from `Kama.Domain`.

Suggested project names:

- `Kama.ExternalServices.Client.Abstractions` — interfaces, request/response DTOs, error types.
- `Kama.ExternalServices.Client` — concrete HTTP implementations.

The existing `src/SDK/SabtAhval/` projects are an early prototype of this pattern. Going forward, new SDK clients should consolidate under the names above instead of growing one SDK project per module.

---

## F. ExternalIntegration Core

A shared `ExternalIntegration` library will be created **early**, before more connectors land, so each connector does not re-implement HTTP plumbing, masking, retry, and logging. The placeholder abstractions project already exists at [`src/Common/Kama.ExternalIntegration.Abstractions/`](../../src/Common/Kama.ExternalIntegration.Abstractions/) (CORE-001).

Suggested project names:

- `Kama.ExternalIntegration.Abstractions` — contracts and primitives.
- `Kama.ExternalIntegration` — default implementations.

Responsibilities:

| Component                         | Purpose                                                                                                                                                                 |
| --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ExternalCallContext`             | Per-call ambient context: correlation id, trace id, provider id, operation name, tenant, masking policy.                                                                |
| `ExternalCallResult<T>`           | Standardized envelope for outbound calls. Carries data, normalized error, latency, attempt count, and downstream codes. Mappable to `Kama.Domain.Result<T>`.            |
| `ExternalErrorType`               | Normalized error categories (Timeout, NetworkError, ProviderRejected, AuthFailure, InvalidRequest, NotFound, RateLimited, Unknown). Used for retry/alerting decisions.  |
| `ExternalCallKind`                | Query / Command / Notification — drives logging detail and idempotency expectations.                                                                                    |
| `IExternalCallInvoker`            | Single entry point for connectors. Wraps the call with masking, hashing, retry/resilience, timeout, logging, and metrics.                                               |
| Operational invocation log        | Contracts (`IExternalCallLogger`, log record schema) that every connector emits via the invoker. Sink-agnostic (Console/MongoDB/Serilog today).                         |
| Sensitive-data masking            | Field-level masking rules (national codes, mobile numbers, passwords, tokens) for both request and response logging.                                                    |
| Request hashing                   | Deterministic hash of normalized request payload, used as a log key, dedup key, and short-term idempotent cache key.                                                    |
| Retry / resiliency integration    | Built on top of `Microsoft.Extensions.Http.Resilience` (already referenced by the API host). Per-provider policies configurable from options.                           |
| Timeout handling                  | Explicit per-call timeout separate from HTTP client default; surfaced as `ExternalErrorType.Timeout` rather than raw `TaskCanceledException`.                           |
| Trace / log / metric enrichment   | Propagates `Activity` tags, Serilog log scope properties, and (future) OTel metrics so every external call is traceable end-to-end.                                     |
| Provider error normalization      | Mapping helpers that turn provider-specific error codes into `ExternalErrorType` + a normalized `Error` for the connector to return.                                    |

Once this exists, the per-connector `*GsbService` and `*ApiManagementService` classes should call `IExternalCallInvoker` instead of constructing `HttpClient` / Flurl requests directly.

---

## G. Naming Convention

Goal: stop adding new Finglish names while avoiding disruptive renames of existing modules.

Rules:

- **New technical names** (projects, namespaces, classes, route segments) use **English names or official acronyms**.
- **Existing legacy Finglish module names are not renamed immediately.** Renames happen later in explicit, isolated tasks (one module per task, with route compatibility shims when needed). See section I.
- **Persian/Finglish strings may be preserved** as:
  - `DisplayNameFa` on domain types,
  - `LegacyName` constants for compatibility,
  - documentation text,
  - config-key descriptions,
  - admin UI labels.

### Legacy → Future technical name mapping

| Current / Legacy Name   | Future Technical Name                                  |
| ----------------------- | ------------------------------------------------------ |
| SabtAhval               | CivilRegistry                                          |
| Shahkar                 | Shahkar                                                |
| PostalCode              | PostalCode                                             |
| Sms                     | SmsConnector                                           |
| CentralBank             | CentralBank                                            |
| ICT                     | Ict                                                    |
| BonyadShahid            | MartyrsFoundation                                      |
| VezarateOlum            | MinistryOfScience                                      |
| SabteAsnadVaAmlak       | PropertyRegistration or DeedsAndPropertiesRegistration |
| Gomrok                  | Customs                                                |
| BankAccountManagement   | BankAccountManagement                                  |

---

## H. Feature Naming Convention

### Operation naming

- Pattern: **Verb + Object + OptionalQualifier**.
- Use `Query` for read/inquiry operations with no external side effect on the provider.
- Use `Command` for operations with external side effects or local state changes (e.g. `SendSms`, all the `SendItemsInfoFor*` legal-person-review operations).

### Folder structure (connector modules)

```
Features/<OperationName>/
    <OperationName>Query.cs   or   <OperationName>Command.cs
    <OperationName>QueryHandler.cs   or   <OperationName>CommandHandler.cs
    <OperationName>QueryValidator.cs or   <OperationName>CommandValidator.cs
    <OperationName>Endpoint.cs
    Shared/   (DTOs scoped to this operation, if any)
```

### Provider-specific logic

Lives under `Providers/<ProviderName>/` inside the module, e.g.:

```
Providers/Gsb/CivilRegistryGsbClient.cs
Providers/ApiManagement/CivilRegistryApiManagementClient.cs
```

Providers must not bleed into the public feature name. A feature is `GetPersonIdentity`, not `GetPersonIdentityFromGateway`.

### Examples

- `GetPersonIdentity` — replaces today's `PersonInquiry` / `getEstelam3`.
- `GetPersonImage` — replaces today's `GetPersonImage` (already aligned).
- `ValidateMobileOwnership` — Shahkar phone↔national-ID check.
- `GetAddressByPostalCode` — PostalCode lookup.
- `ValidatePostalCodeFormat` — local format check, no external call.
- `GetShebaInquiry` — Central Bank Sheba validation.
- `SendSms` — Magfa send.
- `GetSmsStatus` — delivery status query.

---

## I. Known Future Refactoring Tasks

The following tasks are **not part of this document**. They are listed here so they are not lost and can be scheduled individually. Each should be its own ticket with its own route-compatibility plan.

- [ ] Add ExternalIntegration Core (`Kama.ExternalIntegration.Abstractions` placeholder is in place; add the implementation project and migrate one connector as the reference).
- [ ] Add SDK Client projects (`Kama.ExternalServices.Client.Abstractions`, `Kama.ExternalServices.Client`); deprecate per-module SDKs under `src/SDK/`.
- [ ] Rename `SabtAhval` → `CivilRegistry` (module project, namespace, route prefix, config section).
- [ ] Rename `VezarateOlum` → `MinistryOfScience`.
- [ ] Rename `BonyadShahid` → `MartyrsFoundation`.
- [ ] Decide final English name for `SabteAsnadVaAmlak` (`PropertyRegistration` vs `DeedsAndPropertiesRegistration`) and apply.
- [ ] Rename `Gomrok` → `Customs` if confirmed.
- [ ] Standardize feature names across existing modules to the Verb+Object pattern (section H).
- [ ] Move `Sms` from provider-centric public features to operation-centric features (`SendSms`, `GetSmsStatus`).
- [ ] **Consider Management modules later only if a new architecture decision approves them.** Today they are explicitly out of scope (section C).
