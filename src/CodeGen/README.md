# NDB.Platform.CodeGen

CRUD code generator — scaffolds handlers, DTOs, and controllers from EF entity metadata using Handlebars templates.

---

## Namespaces

```
NDB.Platform.CodeGen
NDB.Platform.CodeGen.Abstractions
NDB.Platform.CodeGen.Engine
NDB.Platform.CodeGen.Implementations
NDB.Platform.CodeGen.Models
NDB.Platform.CodeGen.Utilities
```

---

## Key Types

| Type | Description |
|---|---|
| `CrudTemplateEngine` | Main engine — generates all CRUD files for a single entity |
| `TemplateRenderer` | Compiles and renders a Handlebars template with a token dictionary |
| `EmbeddedTemplateProvider` | Loads `.hbs` templates from embedded resources |
| `DefaultCrudTemplateProvider` | 10 built-in templates: Command, Query, DTO, Controller |
| `DefaultTokenBuilder` | Builds the token dictionary from `IEntityType` metadata |
| `DefaultAttributeBuilder` | Generates C# property declarations for template tokens |
| `DefaultEntityRule` | Rules: exclude audit fields, detect views, detect Active field |
| `CrudTemplate` | Metadata for a single template (name, type, file, folder, pattern) |
| `CrudType` | Enum: `Command`, `Query`, `Dto`, `Controller` |
| `EntityToken` | Token model for template rendering |
| `CodeGenOptions` | Namespace and output folder configuration |
| `EfEntityExtensions` | `TryGetPrimaryKeyProperty()` — EF metadata helper |

---

## Default Templates (10 files)

```
Command/
  Add{Entity}Handler.cs
  Edit{Entity}Handler.cs
  Delete{Entity}Handler.cs
Query/
  Get{Entity}ByIdHandler.cs
  Get{Entity}ListHandler.cs
  Get{Entity}PagedHandler.cs
Object/
  {Entity}Request.cs
  {Entity}Response.cs
  {Entity}Contract.cs
{Entity}Controller.cs
```

---

## PowerShell Scaffold (fastest path)

After installing the package, PowerShell scripts are available at `CodeTemplates/CodeGen/`:

```powershell
# From the consuming project root:
.\CodeTemplates\CodeGen\Scaffolding.ps1 `
    -Entity    "Product" `
    -Namespace "MyApp.Core.Catalog" `
    -Provider  "PostgreSql"
    # Or: -Provider "SqlServer"
```

Output is written to `Generated/Product/`.

---

## Programmatic API

```csharp
// Register:
builder.Services.AddNdbCodeGen();

// Inject and generate:
public class MyGenerator(CrudTemplateEngine engine, IDesignTimeDbContextFactory<AppDbContext> factory)
{
    public void Run()
    {
        using var db = factory.CreateDbContext([]);

        foreach (var entity in db.Model.GetEntityTypes())
        {
            engine.Generate(
                entity:    entity,
                contextNs: "MyApp.Data",
                modelNs:   "MyApp.Data.Model",
                basePath:  "src/MyApp.Core"
            );
        }
    }
}
```

---

## Custom Templates

Copy `.hbs` files from `CodeTemplates/CodeGen/` into your project and edit them.
Then inject `EmbeddedTemplateProvider` with your own assembly:

```csharp
services.AddSingleton<ITemplateProvider>(
    _ => new EmbeddedTemplateProvider(typeof(MyCustomTemplates).Assembly));
```

---

## Custom Entity Rules

```csharp
public class MyEntityRule : IEntityRule
{
    public bool IsView(IEntityType entity) => /* custom logic */;
    public bool HasActive(IEntityType entity) =>
        entity.GetProperties().Any(p => p.Name == "Status");
    public bool IsExcluded(string propertyName) =>
        new DefaultEntityRule().IsExcluded(propertyName) || propertyName == "TenantId";
}

// Override after AddNdbCodeGen:
services.AddNdbCodeGen();
services.AddSingleton<IEntityRule, MyEntityRule>();
```

---

## Available Template Tokens

| Token | Example value |
|---|---|
| `{{ns}}` | `MyApp.Core.Catalog` |
| `{{modelNs}}` | `MyApp.Data.Model` |
| `{{Entity}}` | `Product` |
| `{{PkName}}` | `Id` |
| `{{PkType}}` | `Guid` |
| `{{AddAttributes}}` | C# property declarations for AddCommand |
| `{{EditAttributes}}` | C# property declarations for EditCommand |
| `{{ResponseAttributes}}` | C# property declarations for Response DTO |
| `{{Block}}` | `true` if the entity has an Active field (soft-delete) |
| `{{IsView}}` | `true` if the entity is mapped to a database view |
