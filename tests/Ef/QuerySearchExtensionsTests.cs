using FluentAssertions;
using NDB.Platform.Data.Tests.TestHelpers;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class QuerySearchExtensionsTests
{
    private static IQueryable<TestEntity> CreateSearchData()
    {
        return new List<TestEntity>
        {
            new() { Id = 1, Name = "Alice Smith", Description = "Manager" },
            new() { Id = 2, Name = "Bob Jones", Description = "Developer" },
            new() { Id = 3, Name = "Charlie Brown", Description = "Manager" }
        }.AsQueryable();
    }

    [Fact]
    public void ApplySearch_KeywordFound_ReturnsMatchingItems()
    {
        // Arrange
        var query = CreateSearchData();

        // Act
        var result = query.ApplySearch("alice", "Name", "Description").ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Alice Smith");
    }

    [Fact]
    public void ApplySearch_KeywordNotFound_ReturnsEmpty()
    {
        // Arrange
        var query = CreateSearchData();

        // Act
        var result = query.ApplySearch("xyz-not-exist", "Name").ToList();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void ApplySearch_EmptyKeyword_ReturnsAllItems()
    {
        // Arrange
        var query = CreateSearchData();

        // Act
        var result = query.ApplySearch("", "Name").ToList();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public void ApplySearch_SearchAcrossMultipleFields_FindsInDescription()
    {
        // Arrange
        var query = CreateSearchData();

        // Act
        var result = query.ApplySearch("Manager", "Name", "Description").ToList();

        // Assert
        result.Should().HaveCount(2);
    }
}
