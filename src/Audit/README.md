# NDB.Platform.Audit

EF Core audit trail — intercepts `SaveChanges` and records every mutation automatically.

---

## Namespaces

```
NDB.Platform.Audit
NDB.Platform.Audit.Behaviors
NDB.Platform.Audit.Extensions
```

---

## Key Types

| Type | Description |
|---|---|
| `IAuditableEntity` | Marker interface — implement on any entity that needs auditing |
| `IAuditWriter` | Storage contract — implement in the consuming project |
| `IAuditContext` | Scoped context that holds actor info (backed by `AsyncLocal`) |
| `IAuditService` | Builds and dispatches `AuditEntry` records to all registered writers |
| `AuditEntry` | One audit record — entity, action, actor, timestamp, and field changes |
| `AuditChange` | A single field-level change (property, old value, new value) |
| `AuditOptions` | Configuration — `EnableActorBehavior` (default: `true`) |
| `AuditActorBehavior<T,R>` | Mediator pipeline behavior — injects actor from `IActorAccessor` into `IAuditContext` |
| `DbContextAuditExtensions` | `SaveChangesWithAuditAsync()` — save and capture audit in one call |
| `ChangeTrackerExtensions` | `GetAuditableEntries()`, `HasAuditableChanges()` |

---

## Setup

```csharp
// Program.cs
builder.Services.AddNdbAudit();

// With options:
builder.Services.AddNdbAudit(opt => opt.EnableActorBehavior = false);

// Register your IAuditWriter implementation:
builder.Services.AddScoped<IAuditWriter, MyAuditWriter>();
```

---

## Mark an Entity for Auditing

```csharp
public class User : IAuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
}
```

---

## DbContext

```csharp
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        => this.SaveChangesWithAuditAsync(ct);
}
```

> **Important:** `SaveChangesWithAuditAsync` captures entries from the ChangeTracker *before*
> calling `base.SaveChangesAsync`. After the save, all entity states revert to `Unchanged`
> and the diff is no longer readable.

---

## Implementing IAuditWriter

The library does not include a storage implementation — that belongs in the consuming project.

```csharp
public class DbAuditWriter(AppDbContext db) : IAuditWriter
{
    public async Task WriteAsync(IEnumerable<AuditEntry> entries, CancellationToken ct)
    {
        foreach (var entry in entries)
        {
            db.AuditLogs.Add(new AuditLog
            {
                Entity    = entry.Entity,
                EntityId  = entry.EntityId,
                Action    = entry.Action,
                Actor     = entry.Actor,
                ActorId   = entry.ActorId,
                Timestamp = entry.Timestamp,
                Changes   = JsonSerializer.Serialize(entry.Changes)
            });
        }
        await db.SaveChangesAsync(ct);
    }
}
```

---

## AuditActorBehavior

Automatically registered by `AddNdbAudit()` unless `EnableActorBehavior = false`.

Per-request flow:
1. Reads `AuditActor` from `IActorAccessor.GetCurrent()` (populated from JWT claims by `AddNdbJwt()`)
2. Calls `IAuditContext.BeginScope(actor)` — sets actor on the `AsyncLocal` scope
3. Executes the handler (`await next(...)`)
4. Scope is disposed — actor context is restored to its previous value

> For background jobs or CLI contexts where there is no `HttpContext`, set the context manually:
> `auditContext.BeginScope(new AuditActor { Actor = "system", ActorId = "..." })`

---

## AuditEntry Schema

```
Entity        — class name (e.g. "User")
EntityId      — primary key value (serialized to string)
Action        — "Added" | "Modified" | "Deleted"
Actor         — username from the JWT claim
ActorId       — user ID from the JWT sub claim
CorrelationId — request correlation ID
Timestamp     — DateTime.UtcNow at the point of SaveChanges
Changes[]     — populated only for "Modified" operations
  └ Property  — property name
  └ OldValue  — value before the change
  └ NewValue  — value after the change
```
