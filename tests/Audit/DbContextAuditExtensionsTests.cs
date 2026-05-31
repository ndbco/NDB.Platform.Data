using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.Audit;
using NDB.Platform.Audit.Extensions;
using NDB.Platform.Audit.Internal;
using NDB.Platform.Data.Tests.TestHelpers;
using NSubstitute;
using Xunit;

namespace NDB.Platform.Data.Tests.Audit;

public sealed class DbContextAuditExtensionsTests
{
    [Fact]
    public async Task SaveChangesWithAuditAsync_WhenAuditServiceNull_StillSaves()
    {
        // Arrange — context tanpa IAuditService di DI
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "NoAuditService" });

        // Act — tidak throw meski tidak ada IAuditService
        var rows = await db.SaveChangesWithAuditAsync();

        // Assert
        rows.Should().Be(1);
        (await db.TestEntities.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task SaveChangesWithAuditAsync_CapturesEntriesBeforeSave()
    {
        // Arrange — verify bahwa entries dicapture dari ChangeTracker SEBELUM save
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "CaptureBeforeSave" });

        var capturedBeforeSave = AuditEntryBuilder.Build(db.ChangeTracker, new AuditContext());
        capturedBeforeSave.Should().HaveCount(1, "entries should exist before save");

        // Act
        await db.SaveChangesWithAuditAsync();

        // After save — ChangeTracker is cleared
        var capturedAfterSave = AuditEntryBuilder.Build(db.ChangeTracker, new AuditContext());
        capturedAfterSave.Should().BeEmpty("ChangeTracker is cleared after save");
    }

    [Fact]
    public async Task SaveChangesWithAuditResultAsync_WhenAuditServiceNull_ReturnsEmptyEntries()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "X" });

        // Act
        var (rows, entries) = await db.SaveChangesWithAuditResultAsync();

        // Assert
        rows.Should().Be(1);
        entries.Should().BeEmpty("no IAuditService registered means no audit capture");
    }

    [Fact]
    public async Task SaveChangesWithAuditResultAsync_WhenNoChanges_ReturnsZeroRows()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        // No changes added

        // Act
        var (rows, entries) = await db.SaveChangesWithAuditResultAsync();

        // Assert
        rows.Should().Be(0);
        entries.Should().BeEmpty();
    }

    [Fact]
    public async Task SaveChangesWithAuditAsync_MultipleEntitiesAdded_AllSaved()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Name = "Entity1" });
        db.TestEntities.Add(new TestEntity { Name = "Entity2" });
        db.TestEntities.Add(new TestEntity { Name = "Entity3" });

        // Act
        var rows = await db.SaveChangesWithAuditAsync();

        // Assert
        rows.Should().Be(3);
        (await db.TestEntities.CountAsync()).Should().Be(3);
    }

    [Fact]
    public void AuditEntryBuilder_CapturesModifiedFields_CorrectOldAndNewValues()
    {
        // Arrange — verify AuditEntryBuilder.Build works correctly for capture-before-save pattern
        using var db = TestDbContextFactory.Create();
        db.TestEntities.Add(new TestEntity { Id = 1, Name = "OriginalName" });
        db.SaveChanges();

        var entity = db.TestEntities.Find(1)!;
        entity.Name = "UpdatedName";

        var auditCtx = Substitute.For<IAuditContext>();
        auditCtx.Actor.Returns("EditUser");

        // Act — capture sebelum save
        var entries = AuditEntryBuilder.Build(db.ChangeTracker, auditCtx);

        // Assert
        entries.Should().HaveCount(1);
        entries[0].Action.Should().Be("Modified");
        var nameChange = entries[0].Changes.First(c => c.Property == "Name");
        nameChange.OldValue.Should().Be("OriginalName");
        nameChange.NewValue.Should().Be("UpdatedName");
    }
}
