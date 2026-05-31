using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.Abstraction.Requests;
using NDB.Platform.Data.Tests.TestHelpers;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class PagingExtensionsTests
{
    private static async Task<TestDbContext> CreateAndSeedAsync(int count)
    {
        var db = TestDbContextFactory.Create();
        for (var i = 1; i <= count; i++)
        {
            db.TestEntities.Add(new TestEntity { Name = $"Item{i}" });
        }

        await db.SaveChangesAsync();
        return db;
    }

    [Fact]
    public async Task ToPagedResultAsync_CorrectPageAndPageSize()
    {
        // Arrange
        using var db = await CreateAndSeedAsync(10);
        var paging = new PagingRequest { Page = 2, PageSize = 3 };

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToPagedResultAsync(paging, e => e.Name!, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(3);
        result.PageInfo.Page.Should().Be(2);
        result.PageInfo.PageSize.Should().Be(3);
    }

    [Fact]
    public async Task ToPagedResultAsync_TotalItemsFromCountAsync()
    {
        // Arrange
        using var db = await CreateAndSeedAsync(15);
        var paging = new PagingRequest { Page = 1, PageSize = 5 };

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToPagedResultAsync(paging, e => e.Name!, CancellationToken.None);

        // Assert
        result.PageInfo.TotalItems.Should().Be(15);
        result.PageInfo.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task ToPagedResultAsync_EmptyList_ReturnsEmptyResult()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var paging = new PagingRequest { Page = 1, PageSize = 10 };

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToPagedResultAsync(paging, e => e.Name!, CancellationToken.None);

        // Assert
        result.Items.Should().BeEmpty();
        result.PageInfo.TotalItems.Should().Be(0);
    }

    [Fact]
    public async Task ToPagedResultAsync_FirstPage_CorrectItems()
    {
        // Arrange
        using var db = await CreateAndSeedAsync(5);
        var paging = new PagingRequest { Page = 1, PageSize = 3 };

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToPagedResultAsync(paging, e => e.Id, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(3);
        result.PageInfo.Page.Should().Be(1);
    }

    [Fact]
    public async Task ToListResultAsync_WithSelector_ReturnsAllItems()
    {
        // Arrange
        using var db = await CreateAndSeedAsync(7);

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToListResultAsync(e => e.Name!, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(7);
    }

    [Fact]
    public async Task ToPagedResultAsync_NoSelector_ReturnsEntitiesDirectly()
    {
        // Arrange
        using var db = await CreateAndSeedAsync(4);
        var paging = new PagingRequest { Page = 1, PageSize = 10 };

        // Act
        var result = await db.TestEntities.AsNoTracking()
            .ToPagedResultAsync(paging, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(4);
    }
}
