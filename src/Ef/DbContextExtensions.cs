using Microsoft.EntityFrameworkCore;

namespace NDB.Platform.Ef;

/// <summary>Utility extension methods for <see cref="DbContext"/>.</summary>
public static class DbContextExtensions
{
    /// <summary>
    /// Detaches all tracked entities. Useful before read-only queries
    /// to avoid unnecessary tracking overhead.
    /// </summary>
    public static void DetachAll(this DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries().ToList())
        {
            entry.State = EntityState.Detached;
        }
    }

    /// <summary>Returns true if the given entity is currently tracked by this context.</summary>
    public static bool IsTracked<T>(this DbContext context, T entity)
        where T : class
        => context.Entry(entity).State != EntityState.Detached;
}
