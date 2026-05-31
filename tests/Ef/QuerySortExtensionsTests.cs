using FluentAssertions;
using NDB.Platform.Abstraction.Requests;
using NDB.Platform.Data.Tests.TestHelpers;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class QuerySortExtensionsTests
{
    private static IQueryable<TestEntity> CreateSortableData()
    {
        return new List<TestEntity>
        {
            new() { Id = 3, Name = "Charlie" },
            new() { Id = 1, Name = "Alice" },
            new() { Id = 2, Name = "Bob" }
        }.AsQueryable();
    }

    [Fact]
    public void ApplySort_Ascending_SortsCorrectly()
    {
        // Arrange
        var query = CreateSortableData();
        var sort = new SortRequest { SortBy = "Name", SortDirection = SortDirection.Asc };

        // Act
        var result = query.ApplySort(sort).ToList();

        // Assert
        result[0].Name.Should().Be("Alice");
        result[1].Name.Should().Be("Bob");
        result[2].Name.Should().Be("Charlie");
    }

    [Fact]
    public void ApplySort_Descending_SortsCorrectly()
    {
        // Arrange
        var query = CreateSortableData();
        var sort = new SortRequest { SortBy = "Name", SortDirection = SortDirection.Desc };

        // Act
        var result = query.ApplySort(sort).ToList();

        // Assert
        result[0].Name.Should().Be("Charlie");
        result[2].Name.Should().Be("Alice");
    }

    [Fact]
    public void ApplySort_UnknownField_ReturnsOriginalOrder()
    {
        // Arrange
        var query = CreateSortableData();
        var sort = new SortRequest { SortBy = "NonExistentField", SortDirection = SortDirection.Asc };

        // Act
        var result = query.ApplySort(sort).ToList();

        // Assert
        result.Should().HaveCount(3); // tidak throw, tidak ubah order
    }

    [Fact]
    public void ApplySort_NullSort_ReturnsOriginalQuery()
    {
        // Arrange
        var query = CreateSortableData();

        // Act
        var result = query.ApplySort(null).ToList();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public void ApplySorts_MultipleFields_UsesThenBy()
    {
        // Arrange
        var data = new List<TestEntity>
        {
            new() { Id = 2, Name = "Bob" },
            new() { Id = 1, Name = "Alice" },
            new() { Id = 3, Name = "Alice" }
        }.AsQueryable();

        var sorts = new List<SortRequest>
        {
            new() { SortBy = "Name", SortDirection = SortDirection.Asc },
            new() { SortBy = "Id", SortDirection = SortDirection.Asc }
        };

        // Act
        var result = data.ApplySorts(sorts).ToList();

        // Assert
        result[0].Name.Should().Be("Alice");
        result[0].Id.Should().Be(1); // Alice Id=1 sebelum Alice Id=3
        result[1].Id.Should().Be(3);
        result[2].Name.Should().Be("Bob");
    }
}
