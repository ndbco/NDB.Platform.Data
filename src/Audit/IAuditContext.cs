using NDB.Platform.Abstraction;

namespace NDB.Platform.Audit;

/// <summary>Scoped context that holds actor information for the current request or operation.</summary>
public interface IAuditContext
{
    /// <summary>Actor name or username.</summary>
    string? Actor { get; set; }

    /// <summary>Actor ID from the authentication token.</summary>
    string? ActorId { get; set; }

    /// <summary>Role actor.</summary>
    string? Role { get; set; }

    /// <summary>Correlation ID for distributed tracing.</summary>
    string? CorrelationId { get; set; }

    /// <summary>Begins an audit scope with the given actor. The previous actor context is restored when the scope is disposed.</summary>
    IDisposable BeginScope(AuditActor actor);
}
