namespace NDB.Platform.Audit;

/// <summary>Represents a single field-level change within an audit entry.</summary>
public sealed class AuditChange
{
    /// <summary>Name of the property or column that changed.</summary>
    public string Property { get; init; } = default!;

    /// <summary>Value before the change.</summary>
    public string? OldValue { get; init; }

    /// <summary>Value after the change.</summary>
    public string? NewValue { get; init; }
}
