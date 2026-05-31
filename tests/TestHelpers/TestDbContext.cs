using Microsoft.EntityFrameworkCore;
using NDB.Platform.Audit;

namespace NDB.Platform.Data.Tests.TestHelpers;

public class TestEntity : IAuditableEntity
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public class TestEntityNoAudit
{
    public int Id { get; set; }
    public string? Title { get; set; }
}

public class TestDbContext : DbContext
{
    public DbSet<TestEntity> TestEntities => Set<TestEntity>();
    public DbSet<TestEntityNoAudit> NoAuditEntities => Set<TestEntityNoAudit>();

    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
}

public static class TestDbContextFactory
{
    public static TestDbContext Create()
    {
        var opts = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
            .Options;
        return new TestDbContext(opts);
    }
}
