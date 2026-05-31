using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace NDB.Platform.Audit.Extensions;

/// <summary>Extension methods for saving changes with an integrated audit capture.</summary>
public static class DbContextAuditExtensions
{
    /// <summary>
    /// Captures audit entries from the ChangeTracker, saves changes to the database, then writes
    /// the captured entries to all registered <see cref="IAuditWriter"/> instances.
    /// Capture happens <b>before</b> <c>SaveChangesAsync</c> so the ChangeTracker still reflects pending state changes.
    /// </summary>
    public static async Task<int> SaveChangesWithAuditAsync(
        this DbContext context,
        CancellationToken cancellationToken = default)
    {
        var auditService = TryGetAuditService(context);

        // Capture before saving — after SaveChanges all entity states revert to Unchanged
        List<AuditEntry> capturedEntries = [];
        if (auditService is not null)
        {
            capturedEntries = Internal.AuditEntryBuilder.Build(context.ChangeTracker, GetAuditContext(context));
        }

        var result = await context.SaveChangesAsync(cancellationToken);

        // Write the captured entries
        if (auditService is not null && capturedEntries.Count > 0)
        {
            foreach (var writer in GetWriters(context))
            {
                await writer.WriteAsync(capturedEntries, cancellationToken);
            }
        }

        return result;
    }

    /// <summary>
    /// Captures audit entries, saves changes, and returns the written entries alongside the affected row count.
    /// </summary>
    public static async Task<(int rows, IReadOnlyList<AuditEntry> entries)> SaveChangesWithAuditResultAsync(
        this DbContext context,
        CancellationToken cancellationToken = default)
    {
        var auditService = TryGetAuditService(context);

        // Capture before saving
        List<AuditEntry> capturedEntries = [];
        if (auditService is not null)
        {
            capturedEntries = Internal.AuditEntryBuilder.Build(context.ChangeTracker, GetAuditContext(context));
        }

        var result = await context.SaveChangesAsync(cancellationToken);

        if (auditService is not null && capturedEntries.Count > 0)
        {
            foreach (var writer in GetWriters(context))
            {
                await writer.WriteAsync(capturedEntries, cancellationToken);
            }
        }

        return (result, capturedEntries);
    }

    private static IAuditService? TryGetAuditService(DbContext context)
    {
        try
        {
            return context.GetService<IAuditService>();
        }
        catch
        {
            return null;
        }
    }

    private static IAuditContext GetAuditContext(DbContext context)
    {
        try
        {
            return context.GetService<IAuditContext>() ?? new Internal.AuditContext();
        }
        catch
        {
            return new Internal.AuditContext();
        }
    }

    private static IEnumerable<IAuditWriter> GetWriters(DbContext context)
    {
        try
        {
            return context.GetService<IEnumerable<IAuditWriter>>() ?? [];
        }
        catch
        {
            return [];
        }
    }
}
