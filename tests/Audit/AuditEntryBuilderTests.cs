using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.Audit;
using NDB.Platform.Audit.Internal;
using NDB.Platform.Data.Tests.TestHelpers;
using NSubstitute;
using Xunit;

namespace NDB.Platform.Data.Tests.Audit;

public sealed class AuditEntryBuilderTests
{
    private static IAuditContext CreateContext(string? actor = "TestUser", string? actorId = "user-1", string? correlationId = "corr-1")
    {
        var ctx = Substitute.For<IAuditContext>();
        ctx.Actor.Returns(actor);
        ctx.ActorId.Returns(actorId);
        ctx.CorrelationId.Returns(correlationId);
        return ctx;
    }

    [Fact]
    public void Build_AddedEntity_ReturnsAuditEntryWithAddedAction()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "Test" };
        db.TestEntities.Add(entity);
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Action.Should().Be("Added");
        entries[0].Entity.Should().Be(nameof(TestEntity));
    }

    [Fact]
    public async Task Build_ModifiedEntity_ReturnsAuditEntryWithModifiedAction()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "Original" };
        db.TestEntities.Add(entity);
        await db.SaveChangesAsync();

        entity.Name = "Updated";
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Action.Should().Be("Modified");
    }

    [Fact]
    public async Task Build_DeletedEntity_ReturnsAuditEntryWithDeletedAction()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "ToDelete" };
        db.TestEntities.Add(entity);
        await db.SaveChangesAsync();

        db.TestEntities.Remove(entity);
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Action.Should().Be("Deleted");
    }

    [Fact]
    public async Task Build_UnchangedEntity_ReturnsEmptyList()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "Unchanged" };
        db.TestEntities.Add(entity);
        await db.SaveChangesAsync();

        // Ensure state is Unchanged after save
        db.ChangeTracker.DetectChanges();
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().BeEmpty();
    }

    [Fact]
    public async Task Build_ModifiedEntity_TracksChanges()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "Before", Description = "Desc" };
        db.TestEntities.Add(entity);
        await db.SaveChangesAsync();

        entity.Name = "After";
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        var nameChange = entries[0].Changes.FirstOrDefault(c => c.Property == "Name");
        nameChange.Should().NotBeNull();
        nameChange!.OldValue.Should().Be("Before");
        nameChange.NewValue.Should().Be("After");
    }

    [Fact]
    public void Build_InjectsActorFromContext()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "X" });
        var context = CreateContext(actor: "john.doe", actorId: "uid-42", correlationId: "corr-abc");

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Actor.Should().Be("john.doe");
        entries[0].ActorId.Should().Be("uid-42");
        entries[0].CorrelationId.Should().Be("corr-abc");
    }

    [Fact]
    public void Build_ExtractsPrimaryKey()
    {
        // Arrange — entity dengan Id sudah di-set oleh InMemory setelah SaveChanges
        using var db = TestDbContextFactory.Create();
        var entity = new TestEntity { Name = "PKTest" };
        db.TestEntities.Add(entity);
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].EntityId.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Build_NonAuditableEntity_NotIncluded()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.NoAuditEntities.Add(new TestEntityNoAudit { Title = "No Audit" });
        await db.SaveChangesAsync();

        // Add a non-auditable entity
        db.NoAuditEntities.Add(new TestEntityNoAudit { Title = "New NoAudit" });
        var context = CreateContext();

        // Act
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, context);

        // Assert — non-auditable entities tidak masuk
        entries.Should().BeEmpty();
    }
}
