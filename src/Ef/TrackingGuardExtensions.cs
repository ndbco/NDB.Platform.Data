using Microsoft.EntityFrameworkCore;

namespace NDB.Platform.Ef;

/// <summary>Extension methods for validating EF Core entity tracking state.</summary>
public static class TrackingGuardExtensions
{
    /// <summary>Throws <see cref="InvalidOperationException"/> if the entity is in a non-idle tracking state. Use this to catch accidental modifications outside of a <c>SaveChangesWithAuditAsync</c> call.</summary>
    public static void EnsureNotTracked<T>(this DbContext context, T entity)
        where T : class
    {
        var entry = context.Entry(entity);
        if (entry.State is not EntityState.Detached and not EntityState.Unchanged)
        {
            throw new InvalidOperationException(
                $"Entity {typeof(T).Name} is currently in state {entry.State}. " +
                "Commit changes via SaveChangesWithAuditAsync().");
        }
    }
}
