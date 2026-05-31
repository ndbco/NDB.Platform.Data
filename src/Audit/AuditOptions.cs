namespace NDB.Platform.Audit;

/// <summary>Configuration options for the audit service.</summary>
public sealed class AuditOptions
{
    /// <summary>Whether to register <see cref="Behaviors.AuditActorBehavior{TMessage,TResponse}"/> as a Mediator pipeline behavior. Default: <c>true</c>.</summary>
    public bool EnableActorBehavior { get; set; } = true;
}
