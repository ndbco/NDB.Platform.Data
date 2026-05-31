using Microsoft.EntityFrameworkCore.Metadata;
using NDB.Platform.CodeGen.Abstractions;

namespace NDB.Platform.CodeGen.Implementations;

/// <summary>Default entity rules — excludes standard audit fields, detects database views, and identifies Active fields for soft-delete support.</summary>
public sealed class DefaultEntityRule : IEntityRule
{
    private static readonly HashSet<string> _excluded = new(StringComparer.OrdinalIgnoreCase)
    {
        "id", "active", "isactive", "isdeleted",
        "createby", "create_by", "createdby", "created_by", "createdate", "create_date",
        "updateby", "update_by", "updatedby", "updated_by", "updatedate", "update_date"
    };

    /// <inheritdoc/>
    public bool IsView(IEntityType entity)
    {
        // Use relational annotations to detect view mapping
        var viewName = entity.FindAnnotation("Relational:ViewName")?.Value as string;
        var viewSchema = entity.FindAnnotation("Relational:ViewSchema")?.Value as string;
        return !string.IsNullOrEmpty(viewName) || !string.IsNullOrEmpty(viewSchema);
    }

    /// <inheritdoc/>
    public bool HasActive(IEntityType entity) =>
        entity.GetProperties().Any(p => p.Name.Equals("Active", StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc/>
    public bool IsExcluded(string propertyName) => _excluded.Contains(propertyName);
}
