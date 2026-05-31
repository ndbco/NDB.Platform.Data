using NDB.Platform.Abstraction;

namespace NDB.Platform.Audit.Internal;

internal sealed class AuditContext : IAuditContext
{
    private static readonly AsyncLocal<AuditActor?> _current = new();

    public string? Actor
    {
        get => _current.Value?.Actor;
        set => _current.Value = (_current.Value ?? AuditActor.System) with { Actor = value };
    }

    public string? ActorId
    {
        get => _current.Value?.ActorId;
        set => _current.Value = (_current.Value ?? AuditActor.System) with { ActorId = value };
    }

    public string? Role
    {
        get => _current.Value?.Role;
        set => _current.Value = (_current.Value ?? AuditActor.System) with { Role = value };
    }

    public string? CorrelationId
    {
        get => _current.Value?.CorrelationId;
        set => _current.Value = (_current.Value ?? AuditActor.System) with { CorrelationId = value };
    }

    public IDisposable BeginScope(AuditActor actor)
    {
        var previous = _current.Value;
        _current.Value = actor;
        return new ScopeDisposable(() => _current.Value = previous);
    }

    private sealed class ScopeDisposable : IDisposable
    {
        private readonly Action _restore;

        public ScopeDisposable(Action restore) => _restore = restore;

        public void Dispose() => _restore();
    }
}
