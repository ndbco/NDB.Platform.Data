using FluentAssertions;
using NDB.Platform.Audit;
using NDB.Platform.Audit.Internal;
using NDB.Platform.Data.Tests.TestHelpers;
using NSubstitute;
using Xunit;

namespace NDB.Platform.Data.Tests.Audit;

public sealed class DefaultAuditServiceTests
{
    private static (DefaultAuditService service, IAuditWriter writer1, IAuditWriter writer2) CreateService(string? actor = "TestUser")
    {
        var ctx = Substitute.For<IAuditContext>();
        ctx.Actor.Returns(actor);
        ctx.ActorId.Returns("uid-1");
        ctx.CorrelationId.Returns("corr-1");

        var writer1 = Substitute.For<IAuditWriter>();
        var writer2 = Substitute.For<IAuditWriter>();

        var service = new DefaultAuditService(ctx, [writer1, writer2]);
        return (service, writer1, writer2);
    }

    [Fact]
    public async Task WriteAsync_WithChanges_DispatchesToAllWriters()
    {
        // Arrange
        var (service, writer1, writer2) = CreateService();
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "X" });

        // Act
        await service.WriteAsync(db, CancellationToken.None);

        // Assert
        await writer1.Received(1).WriteAsync(Arg.Any<IEnumerable<AuditEntry>>(), Arg.Any<CancellationToken>());
        await writer2.Received(1).WriteAsync(Arg.Any<IEnumerable<AuditEntry>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task WriteAsync_NoChanges_SkipsWriters()
    {
        // Arrange
        var (service, writer1, writer2) = CreateService();
        using var db = TestDbContextFactory.Create();
        // Tidak ada perubahan

        // Act
        await service.WriteAsync(db, CancellationToken.None);

        // Assert
        await writer1.DidNotReceive().WriteAsync(Arg.Any<IEnumerable<AuditEntry>>(), Arg.Any<CancellationToken>());
        await writer2.DidNotReceive().WriteAsync(Arg.Any<IEnumerable<AuditEntry>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task WriteWithResultAsync_WithChanges_ReturnsEntries()
    {
        // Arrange
        var (service, _, _) = CreateService();
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "Y" });

        // Act
        var entries = await service.WriteWithResultAsync(db, CancellationToken.None);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Action.Should().Be("Added");
    }

    [Fact]
    public async Task WriteWithResultAsync_NoChanges_ReturnsEmptyList()
    {
        // Arrange
        var (service, _, _) = CreateService();
        using var db = TestDbContextFactory.Create();

        // Act
        var entries = await service.WriteWithResultAsync(db, CancellationToken.None);

        // Assert
        entries.Should().BeEmpty();
    }
}
