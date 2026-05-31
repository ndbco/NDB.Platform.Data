using Microsoft.EntityFrameworkCore.Metadata;

namespace NDB.Platform.CodeGen.Abstractions;

/// <summary>Rules applied to an entity during code generation — view detection, Active field presence, and property exclusions.</summary>
public interface IEntityRule
{
    /// <summary>Returns true if the entity is mapped to a database view rather than a table.</summary>
    bool IsView(IEntityType entity);

    /// <summary>Returns true if the entity has an <c>Active</c> or <c>IsActive</c> property for soft-delete support.</summary>
    bool HasActive(IEntityType entity);

    /// <summary>Returns true if the given property should be excluded from generated code (e.g. audit fields, soft-delete flags).</summary>
    bool IsExcluded(string propertyName);
}
