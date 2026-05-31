using Mediator;
using NDB.Platform.Abstraction;

namespace NDB.Platform.Audit.Behaviors;

/// <summary>
/// Mediator pipeline behavior that injects actor information from <see cref="IActorAccessor"/>
/// into <see cref="IAuditContext"/> before handling the request.
/// </summary>
public sealed class AuditActorBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : notnull, IMessage
{
    private readonly IAuditContext _auditContext;
    private readonly IActorAccessor _actorAccessor;

    /// <summary>Initializes AuditActorBehavior.</summary>
    public AuditActorBehavior(IAuditContext auditContext, IActorAccessor actorAccessor)
    {
        _auditContext = auditContext;
        _actorAccessor = actorAccessor;
    }

    /// <inheritdoc />
    public async ValueTask<TResponse> Handle(
        TMessage message,
        CancellationToken cancellationToken,
        MessageHandlerDelegate<TMessage, TResponse> next)
    {
        var actor = _actorAccessor.GetCurrent();
        using (_auditContext.BeginScope(actor))
        {
            return await next(message, cancellationToken);
        }
    }
}
