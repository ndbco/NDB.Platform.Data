# NDB.Platform.Ef

IQueryable extension utilities for EF Core — pagination, filtering, sorting, search, tracking guards, and constraint detection.

---

## Namespace

```
NDB.Platform.Ef
```

---

## Types

| Type | Description |
|---|---|
| `PagingExtensions` | `ToPagedResultAsync()`, `ToListResultAsync()` — paginate to `PagedResult<T>` / `ListResult<T>` |
| `QueryFilterExtensions` | `ApplyFilter()` — applies a `FilterRequest` (keyword + fields) to a query |
| `QuerySortExtensions` | `ApplySort()`, `ApplySorts()` — applies `SortRequest` sorting |
| `QuerySearchExtensions` | `ApplySearch()`, `WhereContainsIgnoreCase()` — keyword search |
| `DbContextExtensions` | `DetachAll()`, `IsTracked()` |
| `DbUpdateExceptionExtensions` | `IsUniqueViolation()`, `IsForeignKeyViolation()`, `IsConcurrencyViolation()` |
| `TrackingGuardExtensions` | `EnsureNotTracked()` — throws if an entity is in a non-idle state |

---

## Pagination

```csharp
using NDB.Platform.Ef;

// With a projection selector:
var paged = await db.Users
    .Where(u => u.IsActive)
    .ToPagedResultAsync(request, u => new UserResponse { Id = u.Id, Name = u.Name }, ct);
// → PagedResult<UserResponse> { Items, Page, PageSize, TotalItems, TotalPages }

// Without projection (returns entities directly):
var paged = await db.Users.ToPagedResultAsync(request, ct);

// Flat list (no pagination):
var list = await db.Roles.ToListResultAsync(r => new RoleDto(r.Id, r.Name), ct);
```

`PagingRequest` comes from `NDB.Platform.Abstraction.Requests`:
```csharp
public record PagingRequest(int Page = 1, int PageSize = 20);
```

---

## Filter and Sort

```csharp
var result = await db.Products
    .ApplyFilter(new FilterRequest { Keyword = "laptop", Fields = ["Name", "Description"] })
    .ApplySort(new SortRequest { SortBy = "Name", SortDirection = SortDirection.Asc })
    .ToPagedResultAsync(paging, ct);

// Multiple sorts:
var result = await db.Orders
    .ApplySorts([
        new SortRequest { SortBy = "Status" },
        new SortRequest { SortBy = "CreatedAt", SortDirection = SortDirection.Desc }
    ])
    .ToListAsync(ct);
```

---

## Search

### `ApplySearch` — in-memory safe, unit test friendly

```csharp
// Search across multiple fields using ToLowerInvariant + Contains:
var result = db.Users.ApplySearch("john", ["Name", "Email"]);
```

### `WhereContainsIgnoreCase` — provider-aware case-insensitive search

```csharp
// PostgreSQL: ILIKE (native, case-insensitive on all collations)
// SQL Server / SQLite / InMemory: falls back to EF.Functions.Like
var result = await db.Users
    .WhereContainsIgnoreCase(u => u.Email, searchTerm, dbContext)
    .ToListAsync(ct);
```

> **Note:** Use `WhereContainsIgnoreCase` for production search on PostgreSQL.
> `ApplySearch` uses `ToLowerInvariant + Contains`, which does not generate `ILIKE` in Postgres —
> the expression is evaluated in-memory after fetching.

---

## Constraint Violation Detection

```csharp
try
{
    await db.SaveChangesAsync(ct);
}
catch (DbUpdateException ex) when (ex.IsUniqueViolation())
{
    return Result.Conflict("Email is already in use.");
}
catch (DbUpdateException ex) when (ex.IsForeignKeyViolation())
{
    return Result.BadRequest("Referenced record not found.");
}
```

`IsUniqueViolation()` and `IsForeignKeyViolation()` are **provider-agnostic** — they use message pattern matching rather than catching Npgsql or SqlClient exception types directly.

---

## DbContext Utilities

```csharp
// Detach all tracked entities (useful before read-only queries):
dbContext.DetachAll();

// Check if an entity is currently tracked:
if (dbContext.IsTracked(user))
{
    // ...
}
```

---

## Tracking Guard

```csharp
// Throws InvalidOperationException if the entity is in a non-idle tracking state:
dbContext.EnsureNotTracked(entity);
```

Useful in unit tests or services that must not commit entities still in a pending state.
