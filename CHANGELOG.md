# Changelog — NDB.Platform.Data

All notable changes documented here. Format: [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [1.0.0] — 2026-05-31

### First stable release

- **Dependency**: `NDB.Platform.Core 1.0.0` via PackageReference (NuGet). Previously a dev-time ProjectReference.
- All Core contracts are now available as transitive dependencies:
  - `IPermissionResolver`, `IFileStore`, `IExportRenderer`
  - `INotificationDispatcher`, `INotificationHub`, `IMessageHub`
  - `DistributedCacheExtensions`, `IRegionService`
- Authors & Company updated to **PT. Navigate Digital Boundaries**
- GitHub URL updated to `github.com/ndbco/NDB.Platform.Data`

---

## [2.0.0-alpha.4] — 2026-05-24

### Added
- **Audit**: `IAuditContext.BeginScope(AuditActor)` now accepts `NDB.Platform.Abstraction.AuditActor` from Core (unified type) (FIX C-06)
- **Audit**: `AuditActorBehavior` refactored — injects `IActorAccessor` (Core) instead of `IAccessTokenProvider`
  - `actor = actorAccessor.GetCurrent()` — clean, type-safe, no manual token parsing

### Changed (BREAKING)
- **Audit**: `NDB.Platform.Audit.AuditActor` record removed from Data — replaced by `NDB.Platform.Abstraction.AuditActor` from Core
  - **Migration**: Replace `using NDB.Platform.Audit;` with `using NDB.Platform.Abstraction;` in files that reference `AuditActor`
- **Audit**: `AuditActorBehavior` constructor changed — second parameter is now `IActorAccessor` instead of `IAccessTokenProvider`
  - **Migration**: Ensure `IActorAccessor` is registered in DI (via `AddNdbCqrs()` or `AddNdbJwt()` from the API package)
- **Audit/Client** moved to `NDB.Platform.Audit.NdbService` (new optional package)
  - **Migration**: Remove `AddNdbAuditClient()` from Data DI; use `AddNdbAuditNdbService()` from the new package
  - Namespace: `NDB.Platform.Audit.Client.*` → `NDB.Platform.Audit.NdbService.Client.*`
- **Audit/Publishing** moved to `NDB.Platform.Audit.NdbService` (new optional package)
  - **Migration**: Remove `AddNdbDbContextAuditPublisher()` from Data DI; use the new extension from the NdbService package
  - Namespace: `NDB.Platform.Audit.Publishing.*` → `NDB.Platform.Audit.NdbService.Publishing.*`
- **csproj**: Removed `Hangfire.Core` and `Microsoft.Extensions.Http` dependencies (no longer needed after the Client/Publishing split)

### Fixed
- FIX C-06: `AuditActorBehavior` no longer hardcodes `"TOKEN_BEARER"` — uses `IActorAccessor.GetCurrent()` which reads the actual JWT claims

---

## [2.0.0-alpha.3] — 2026-05-24

### Added
- **Ef**: `WhereContainsIgnoreCase<T>(selector, searchTerm, DbContext)` — provider-agnostic case-insensitive search (D-DN-006 / C-04)
  - PostgreSQL: ILIKE via Npgsql reflection (Lazy cached, no direct Npgsql dependency)
  - SQL Server / SQLite / InMemory: EF.Functions.Like fallback
  - `%`, `_`, `\` characters in search term are escaped (injection prevention)
- **Ef**: `QuerySearchExtensions.Configure(ILogger)` — optional logger for fallback warning (CA1848 compliant)
- **Ef**: `QuerySearchLogMessages` — `[LoggerMessage]` delegate for Npgsql fallback warning (EventId 8001)

### Changed
- **Ef**: `ApplySearch` overloads retain ToLowerInvariant+Contains expression (in-memory safe, backward compat)
  - `ApplySearch(IReadOnlySet<string>)` — unchanged behavior
  - `ApplySearch(params string[])` — unchanged behavior

### Fixed
- C-04: `WhereContainsIgnoreCase` real ILIKE/LIKE branching per provider — previously used ToLowerInvariant only (no DB-level case-insensitive SQL generated for Npgsql)

---

## [Unreleased] - 2026-05-20

### Added
- Audit namespace: IAuditableEntity, AuditEntry, AuditChange, IAuditWriter, IAuditContext, IAuditService
- Audit internal: AuditContext (AsyncLocal scope), DefaultAuditService, AuditEntryBuilder
- Audit extensions: DbContextAuditExtensions.SaveChangesWithAuditAsync(), ChangeTrackerExtensions
- Audit behaviors: AuditActorBehavior (Mediator pipeline, injects actor from IAccessTokenProvider)
- Ef extensions: PagingExtensions, QueryFilterExtensions, QuerySortExtensions, QuerySearchExtensions, DbContextExtensions, TrackingGuardExtensions
- CodeGen: HandlebarsCodeGenerator, CrudTemplateEngine, EmbeddedTemplateProvider, DefaultTokenBuilder, DefaultAttributeBuilder, DefaultEntityRule
- CodeGen Handlebars templates (.hbs embedded): Command (Add/Edit/Delete), Query (GetById/GetList/GetPaged), Object (Request/Response/Contract), Controller
- PowerShell: Scaffolding.ps1 template (multi-provider: SqlServer + PostgreSql)
- DependencyInjection: AddNdbAudit(), AddNdbCodeGen() extension methods

### Notes
- Currently uses ProjectReference to NDB.Platform.Core. Will swap to PackageReference after Core published to NuGet.
- Provider DB agnostic: no SqlServer/Npgsql/SQLite in main csproj. Install provider at project consumer level.
