using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.CodeGen.Implementations;
using Xunit;

namespace NDB.Platform.Data.Tests.CodeGen;

public sealed class DefaultEntityRuleTests
{
    private readonly DefaultEntityRule _rule = new();

    [Theory]
    [InlineData("id", true)]
    [InlineData("Id", true)]
    [InlineData("ID", true)]
    [InlineData("active", true)]
    [InlineData("Active", true)]
    [InlineData("isdeleted", true)]
    [InlineData("createby", true)]
    [InlineData("createdby", true)]
    [InlineData("updatedate", true)]
    [InlineData("Name", false)]
    [InlineData("Email", false)]
    [InlineData("ProductCode", false)]
    public void IsExcluded_VariousFields_ReturnsCorrectResult(string propertyName, bool expected)
    {
        // Act
        var result = _rule.IsExcluded(propertyName);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void HasActive_EntityWithActiveProperty_ReturnsTrue()
    {
        // Arrange — use DbContext to build proper model
        var options = new DbContextOptionsBuilder<DbContextWithActive>()
            .UseInMemoryDatabase($"HasActiveTest_{Guid.NewGuid()}")
            .Options;
        using var db = new DbContextWithActive(options);
        var entityType = db.Model.FindEntityType(typeof(EntityWithActive))!;

        // Debug: verify what properties are actually in the model
        var propNames = entityType.GetProperties().Select(p => p.Name).ToList();
        propNames.Should().Contain("Active", $"Active property must be in EF model. Found: {string.Join(", ", propNames)}");

        // Act
        var result = _rule.HasActive(entityType);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HasActive_EntityWithoutActiveProperty_ReturnsFalse()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<DbContextWithoutActive>()
            .UseInMemoryDatabase($"HasNoActiveTest_{Guid.NewGuid()}")
            .Options;
        using var db = new DbContextWithoutActive(options);
        var entityType = db.Model.FindEntityType(typeof(EntityWithoutActive))!;

        // Act
        var result = _rule.HasActive(entityType);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsView_EntityWithoutViewAnnotation_ReturnsFalse()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<DbContextWithoutActive>()
            .UseInMemoryDatabase($"IsViewTest_{Guid.NewGuid()}")
            .Options;
        using var db = new DbContextWithoutActive(options);
        var entityType = db.Model.FindEntityType(typeof(EntityWithoutActive))!;

        // Act
        var result = _rule.IsView(entityType);

        // Assert
        result.Should().BeFalse();
    }

    // Test entity classes
    private sealed class EntityWithActive
    {
        public int Id { get; set; }
        public bool Active { get; set; }
        public string? Name { get; set; }
    }

    private sealed class EntityWithoutActive
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    // DbContext untuk test entity models
    private sealed class DbContextWithActive : DbContext
    {
        public DbSet<EntityWithActive> Entities => Set<EntityWithActive>();

        public DbContextWithActive(DbContextOptions<DbContextWithActive> options) : base(options) { }
    }

    private sealed class DbContextWithoutActive : DbContext
    {
        public DbSet<EntityWithoutActive> Entities => Set<EntityWithoutActive>();

        public DbContextWithoutActive(DbContextOptions<DbContextWithoutActive> options) : base(options) { }
    }
}
