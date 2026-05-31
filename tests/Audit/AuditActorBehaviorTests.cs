using FluentAssertions;
using Mediator;
using NDB.Platform.Abstraction;
using NDB.Platform.Audit;
using NDB.Platform.Audit.Behaviors;
using NSubstitute;
using Xunit;

namespace NDB.Platform.Data.Tests.Audit;

public sealed class AuditActorBehaviorTests
{
    // Minimal IMessage implementation untuk test
    private sealed record TestMessage : IMessage { }

    [Fact]
    public async Task Handle_WithActor_SetsScopeAndContinues()
    {
        // Arrange
        var auditContext = Substitute.For<IAuditContext>();
        auditContext.BeginScope(Arg.Any<AuditActor>()).Returns(_ => new FakeDisposable());

        var actorAccessor = Substitute.For<IActorAccessor>();
        actorAccessor.GetCurrent().Returns(new AuditActor { Actor = "testuser", ActorId = "u1" });

        var behavior = new AuditActorBehavior<TestMessage, bool>(auditContext, actorAccessor);
        var msg = new TestMessage();
        var nextCalled = false;
        MessageHandlerDelegate<TestMessage, bool> next = (_, _) =>
        {
            nextCalled = true;
            return new ValueTask<bool>(true);
        };

        // Act
        var result = await behavior.Handle(msg, CancellationToken.None, next);

        // Assert
        result.Should().BeTrue();
        nextCalled.Should().BeTrue();
        auditContext.Received(1).BeginScope(Arg.Any<AuditActor>());
    }

    [Fact]
    public async Task Handle_SystemActor_SetsScopeWithSystemActor()
    {
        // Arrange
        var auditContext = Substitute.For<IAuditContext>();
        AuditActor? capturedActor = null;
        auditContext.BeginScope(Arg.Do<AuditActor>(a => capturedActor = a)).Returns(_ => new FakeDisposable());

        var actorAccessor = Substitute.For<IActorAccessor>();
        actorAccessor.GetCurrent().Returns(AuditActor.System);

        var behavior = new AuditActorBehavior<TestMessage, bool>(auditContext, actorAccessor);
        MessageHandlerDelegate<TestMessage, bool> next = (_, _) => new ValueTask<bool>(false);

        // Act
        await behavior.Handle(new TestMessage(), CancellationToken.None, next);

        // Assert
        capturedActor.Should().NotBeNull();
        capturedActor!.Actor.Should().Be("SYSTEM");
    }

    [Fact]
    public async Task Handle_ActorFromAccessor_PropagatesActorInfoToScope()
    {
        // Arrange
        var auditContext = Substitute.For<IAuditContext>();
        AuditActor? capturedActor = null;
        auditContext.BeginScope(Arg.Do<AuditActor>(a => capturedActor = a)).Returns(_ => new FakeDisposable());

        var actorAccessor = Substitute.For<IActorAccessor>();
        actorAccessor.GetCurrent().Returns(new AuditActor
        {
            Actor = "admin",
            ActorId = "u-001",
            Role = "ADMIN",
            CorrelationId = "corr-123"
        });

        var behavior = new AuditActorBehavior<TestMessage, bool>(auditContext, actorAccessor);
        MessageHandlerDelegate<TestMessage, bool> next = (_, _) => new ValueTask<bool>(false);

        // Act
        await behavior.Handle(new TestMessage(), CancellationToken.None, next);

        // Assert
        capturedActor!.Actor.Should().Be("admin");
        capturedActor.ActorId.Should().Be("u-001");
        capturedActor.Role.Should().Be("ADMIN");
        capturedActor.CorrelationId.Should().Be("corr-123");
    }

    [Fact]
    public async Task Handle_ScopeIsDisposedAfterHandler()
    {
        // Arrange
        var auditContext = Substitute.For<IAuditContext>();
        var fakeDisposable = new FakeDisposable();
        auditContext.BeginScope(Arg.Any<AuditActor>()).Returns(fakeDisposable);

        var actorAccessor = Substitute.For<IActorAccessor>();
        actorAccessor.GetCurrent().Returns(AuditActor.System);

        var behavior = new AuditActorBehavior<TestMessage, bool>(auditContext, actorAccessor);
        MessageHandlerDelegate<TestMessage, bool> next = (_, _) => new ValueTask<bool>(true);

        // Act
        await behavior.Handle(new TestMessage(), CancellationToken.None, next);

        // Assert
        fakeDisposable.IsDisposed.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_NextReturnsValue_ReturnsCorrectly()
    {
        // Arrange
        var auditContext = Substitute.For<IAuditContext>();
        auditContext.BeginScope(Arg.Any<AuditActor>()).Returns(_ => new FakeDisposable());

        var actorAccessor = Substitute.For<IActorAccessor>();
        actorAccessor.GetCurrent().Returns(AuditActor.System);

        var behavior = new AuditActorBehavior<TestMessage, bool>(auditContext, actorAccessor);
        MessageHandlerDelegate<TestMessage, bool> next = (_, _) => new ValueTask<bool>(true);

        // Act
        var result = await behavior.Handle(new TestMessage(), CancellationToken.None, next);

        // Assert
        result.Should().BeTrue();
    }

    private sealed class FakeDisposable : IDisposable
    {
        public bool IsDisposed { get; private set; }
        public void Dispose() => IsDisposed = true;
    }
}
