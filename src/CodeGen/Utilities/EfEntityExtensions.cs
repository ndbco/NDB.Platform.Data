using Microsoft.EntityFrameworkCore.Metadata;

namespace NDB.Platform.CodeGen.Utilities;

/// <summary>Extension methods for introspecting EF Core <see cref="IEntityType"/> metadata during code generation.</summary>
public static class EfEntityExtensions
{
    /// <summary>Returns the first primary key property of the entity, or <c>null</c> if no primary key is defined.</summary>
    public static IProperty? TryGetPrimaryKeyProperty(this IEntityType entity)
    {
        var pk = entity.FindPrimaryKey();
        if (pk is null || pk.Properties.Count == 0)
        {
            return null;
        }

        return pk.Properties[0];
    }
}
