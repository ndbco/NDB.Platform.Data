using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace NDB.Platform.Audit.Extensions;

/// <summary>Extension methods for EF Core ChangeTracker introspection.</summary>
public static class ChangeTrackerExtensions
{
    /// <summary>Returns all tracked <see cref="IAuditableEntity"/> entries matching one of the given entity states.</summary>
    public static IEnumerable<EntityEntry> GetAuditableEntries(this ChangeTracker tracker, params EntityState[] states)
    {
        return tracker.Entries<IAuditableEntity>()
            .Where(e => states.Length == 0 || states.Contains(e.State));
    }

    /// <summary>Returns true if any tracked <see cref="IAuditableEntity"/> has a pending add, modify, or delete.</summary>
    public static bool HasAuditableChanges(this ChangeTracker tracker)
    {
        return tracker.Entries<IAuditableEntity>()
            .Any(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);
    }
}
