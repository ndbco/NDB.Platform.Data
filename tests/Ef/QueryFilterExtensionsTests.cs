using FluentAssertions;
using NDB.Platform.Abstraction.Requests;
using NDB.Platform.Data.Tests.TestHelpers;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class QueryFilterExtensionsTests
{
    private static IQueryable<TestEntity> CreateFilterData()
    {
        return new List<TestEntity>
        {
            new() { Id = 1, Name = "Alice", Description = "Frontend Developer" },
            new() { Id = 2, Name = "Bob", Description = "Backend Engineer" },
            new() { Id = 3, Name = "Charlie", Description = "Product Manager" }
        }.AsQueryable();
    }

    [Fact]
    public void ApplyFilter_ByKeywordInSpecificFields_ReturnsMatchingItems()
    {
        // Arrange
        var query = CreateFilterData();
        var filter = new FilterRequest { Keyword = "developer", Fields = ["Description"] };

        // Act
        var result = query.ApplyFilter(filter).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Alice");
    }

    [Fact]
    public void ApplyFilter_NullFilter_ReturnsAllItems()
    {
        // Arrange
        var query = CreateFilterData();

        // Act
        var result = query.ApplyFilter(null).ToList();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public void ApplyFilter_AutoDetectsStringFields_SearchesAllStringProperties()
    {
        // Arrange
        var query = CreateFilterData();
        var filter = new FilterRequest { Keyword = "bob" }; // null Fields = auto-detect

        // Act
        var result = query.ApplyFilter(filter).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Bob");
    }

    [Fact]
    public void ApplyFilter_EmptyKeyword_ReturnsAllItems()
    {
        // Arrange
        var query = CreateFilterData();
        var filter = new FilterRequest { Keyword = "" };

        // Act
        var result = query.ApplyFilter(filter).ToList();

        // Assert
        result.Should().HaveCount(3);
    }
}
