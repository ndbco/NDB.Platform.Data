namespace NDB.Platform.Audit;

/// <summary>Represents a single audit operation (Insert, Update, or Delete) on one entity.</summary>
public sealed class AuditEntry
{
    /// <summary>Entity type name.</summary>
    public string Entity { get; init; } = default!;

    /// <summary>Primary key value, serialized as a string.</summary>
    public string EntityId { get; init; } = default!;

    /// <summary>Operation type: Added, Modified, or Deleted.</summary>
    public string Action { get; init; } = default!;

    /// <summary>Username of the actor who performed the operation.</summary>
    public string? Actor { get; init; }

    /// <summary>Actor ID (user ID from the authentication token).</summary>
    public string? ActorId { get; init; }

    /// <summary>Correlation ID for distributed tracing.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Timestamp of the operation (UTC).</summary>
    public DateTime Timestamp { get; init; }

    /// <summary>Field-level changes. Populated only for Modified operations.</summary>
    public IReadOnlyList<AuditChange> Changes { get; init; } = [];
}
