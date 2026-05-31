using Microsoft.EntityFrameworkCore;

namespace NDB.Platform.Audit;

/// <summary>High-level audit service — builds <see cref="AuditEntry"/> records from the EF ChangeTracker and dispatches them to all registered <see cref="IAuditWriter"/> instances.</summary>
public interface IAuditService
{
    /// <summary>Builds audit entries from the ChangeTracker and writes them to all registered writers.</summary>
    Task WriteAsync(DbContext context, CancellationToken cancellationToken = default);

    /// <summary>Builds audit entries, writes them to all registered writers, and returns the written entries.</summary>
    Task<IReadOnlyList<AuditEntry>> WriteWithResultAsync(DbContext context, CancellationToken cancellationToken = default);
}
