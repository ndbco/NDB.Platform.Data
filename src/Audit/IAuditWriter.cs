namespace NDB.Platform.Audit;

/// <summary>Contract for persisting audit entries. Implement this in the consuming project (single table, event sourcing, etc.).</summary>
public interface IAuditWriter
{
    /// <summary>Writes the given audit entries to the backing store.</summary>
    Task WriteAsync(IEnumerable<AuditEntry> entries, CancellationToken cancellationToken = default);
}
