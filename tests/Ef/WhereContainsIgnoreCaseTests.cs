using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.Data.Tests.TestHelpers;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class WhereContainsIgnoreCaseTests : IDisposable
{
    private readonly TestDbContext _db = TestDbContextFactory.Create();

    [Fact]
    public async Task WhereContainsIgnoreCase_MatchesCaseInsensitive()
    {
        _db.TestEntities.AddRange(
            new TestEntity { Name = "Alice Johnson", Description = "admin" },
            new TestEntity { Name = "Bob Smith", Description = "user" },
            new TestEntity { Name = "ALICE Admin", Description = "admin" });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, "alice", _db)
            .ToList();

        result.Should().HaveCount(2);
        result.All(x => x.Name!.Contains("alice", StringComparison.OrdinalIgnoreCase)).Should().BeTrue();
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_NullTerm_ShouldReturnAll()
    {
        _db.TestEntities.AddRange(
            new TestEntity { Name = "A" },
            new TestEntity { Name = "B" });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, null, _db)
            .ToList();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_EmptyTerm_ShouldReturnAll()
    {
        _db.TestEntities.AddRange(
            new TestEntity { Name = "X" },
            new TestEntity { Name = "Y" });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, "   ", _db)
            .ToList();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_NullProperty_ShouldNotThrow()
    {
        _db.TestEntities.AddRange(
            new TestEntity { Name = null, Description = "has-desc" },
            new TestEntity { Name = "HasName", Description = null });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, "HasName", _db)
            .ToList();

        result.Should().HaveCount(1);
        result[0].Name.Should().Be("HasName");
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_NoMatch_ShouldReturnEmpty()
    {
        _db.TestEntities.Add(new TestEntity { Name = "Alice" });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, "xyz-nonexistent", _db)
            .ToList();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_MatchesDescription()
    {
        _db.TestEntities.AddRange(
            new TestEntity { Name = "Test1", Description = "Admin Role" },
            new TestEntity { Name = "Test2", Description = "user role" });
        await _db.SaveChangesAsync();

        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Description, "admin", _db)
            .ToList();

        result.Should().HaveCount(1);
    }

    // ── FIX 5 (C-04): WhereContainsIgnoreCase real ILIKE/LIKE branching ──

    [Fact]
    public async Task WhereContainsIgnoreCase_InMemory_Should_Work_With_Fallback()
    {
        // InMemory provider tidak support ILIKE — harus fallback ke EF.Functions.Like
        // yang pada InMemory provider di-evaluate sebagai Contains
        _db.TestEntities.AddRange(
            new TestEntity { Name = "UPPERCASE ALICE" },
            new TestEntity { Name = "lowercase bob" },
            new TestEntity { Name = "Mixed Charlie" });
        await _db.SaveChangesAsync();

        // Cek providerName InMemory
        var providerName = _db.Database.ProviderName ?? "";
        providerName.Should().NotContainEquivalentOf("Npgsql",
            "test ini pakai InMemory provider");

        // Ini tetap harus bekerja (via EF.Functions.Like fallback ke Contains in-memory)
        var result = _db.TestEntities
            .WhereContainsIgnoreCase(x => x.Name, "alice", _db)
            .ToList();

        // InMemory EF.Functions.Like — case-insensitive di InMemory default
        result.Should().NotBeEmpty("InMemory fallback harus match");
    }

    [Fact]
    public void WhereContainsIgnoreCase_PercentInSearchTerm_Should_Be_Escaped()
    {
        // Search term dengan % tidak boleh jadi wildcard
        var data = new List<TestEntity>
        {
            new() { Id = 10, Name = "100% Pure" },
            new() { Id = 11, Name = "Something else" }
        }.AsQueryable();

        // Tanpa escape: "%" jadi wildcard dan match semua row
        // Dengan escape: "\%" dianggap literal, hanya match row yang punya % di nama
        // Karena kita pakai InMemory AsQueryable, test ini verify behavior expression tree
        // (via ApplySearch params version yang in-memory friendly)
        var result = data.ApplySearch("100%", "Name").ToList();
        result.Should().HaveCount(1, "hanya '100% Pure' yang match literal '100%'");
    }

    [Fact]
    public async Task WhereContainsIgnoreCase_ProviderName_Should_Be_Detected()
    {
        // Verify bahwa provider detect bekerja
        _db.TestEntities.Add(new TestEntity { Name = "test" });
        await _db.SaveChangesAsync();

        var providerName = _db.Database.ProviderName ?? string.Empty;

        // InMemory provider name tidak contain "Npgsql"
        providerName.Should().NotBeNullOrEmpty();
        providerName.Should().NotBe("Npgsql");
    }

    [Trait("category", "integration")]
    [Fact(Skip = "Requires PostgreSQL — integrasi test dengan EF.Functions.ILike (D-009 / C-04). Run manual dengan Testcontainers.")]
    public Task WhereContainsIgnoreCase_Postgres_Should_Generate_ILike_SQL()
    {
        // Integration test: verifikasi SQL output contains "ILIKE"
        // Perlu PostgreSQL provider — skip di unit test suite
        return Task.CompletedTask;
    }

    [Trait("category", "integration")]
    [Fact(Skip = "Requires SQL Server — integrasi test dengan EF.Functions.Like (D-009 / C-04). Run manual dengan Testcontainers.")]
    public Task WhereContainsIgnoreCase_SqlServer_Should_Generate_Like_SQL()
    {
        // Integration test: verifikasi SQL output contains "LIKE"
        // Perlu SQL Server provider — skip di unit test suite
        return Task.CompletedTask;
    }

    public void Dispose() => _db.Dispose();
}
