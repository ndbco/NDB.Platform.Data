# NDB.Platform.Data — Tests

Unit test suite for NDB.Platform.Data. Multi-targeted: `net8.0` + `net10.0`.

---

## Structure

```
tests/
├── Audit/
│   ├── AuditActorBehaviorTests.cs       — pipeline behavior: injects actor into IAuditContext
│   ├── AuditEntryBuilderTests.cs        — builds AuditEntry from ChangeTracker state
│   ├── DbContextAuditExtensionsTests.cs — SaveChangesWithAuditAsync end-to-end
│   └── DefaultAuditServiceTests.cs      — WriteAsync + WriteWithResultAsync
├── CodeGen/
│   ├── DefaultEntityRuleTests.cs        — IsView, HasActive, IsExcluded
│   ├── EmbeddedTemplateProviderTests.cs — loads embedded .hbs resources
│   └── TemplateRendererTests.cs         — Handlebars token rendering
├── Ef/
│   ├── DbUpdateExceptionExtensionsTests.cs — unique / FK violation detection
│   ├── PagingExtensionsTests.cs            — ToPagedResultAsync + ToListResultAsync
│   ├── QueryFilterExtensionsTests.cs       — ApplyFilter keyword + fields
│   ├── QuerySearchExtensionsTests.cs       — ApplySearch in-memory
│   ├── QuerySortExtensionsTests.cs         — ApplySort single + ApplySorts multi
│   └── WhereContainsIgnoreCaseTests.cs     — LIKE fallback (InMemory provider)
└── TestHelpers/
    └── TestDbContext.cs                    — EF InMemory DbContext for test isolation
```

---

## Running Tests

```bash
# From the NDB.Platform.Data/ root:
dotnet test --configuration Release

# With coverage:
dotnet test --configuration Release \
  --collect:"XPlat Code Coverage" \
  --results-directory ./coverage

# Filter by namespace:
dotnet test --filter "FullyQualifiedName~Audit"
dotnet test --filter "FullyQualifiedName~Ef"
dotnet test --filter "FullyQualifiedName~CodeGen"
```

---

## Coverage Target

≥ 80% line coverage for `NDB.Platform.Data` (internal types and generated code excluded).

---

## TestDbContext

Tests use the EF InMemory provider for isolation — no real database connection required.

```csharp
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseInMemoryDatabase(Guid.NewGuid().ToString())
    .Options;

await using var db = new TestDbContext(options);
```

> `WhereContainsIgnoreCase` tests run against the InMemory provider and fall back to
> `EF.Functions.Like`. To test native ILIKE behavior on PostgreSQL, use integration tests
> against a real database.
