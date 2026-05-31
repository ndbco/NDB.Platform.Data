using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NDB.Platform.Ef;
using Xunit;

namespace NDB.Platform.Data.Tests.Ef;

public sealed class DbUpdateExceptionExtensionsTests
{
    private static DbUpdateException MakeException(string innerMessage) =>
        new("outer", new InvalidOperationException(innerMessage));

    [Theory]
    [InlineData("23505")]
    [InlineData("duplicate key value violates unique constraint")]
    [InlineData("UNIQUE constraint failed")]
    [InlineData("Violation of UNIQUE KEY constraint")]
    public void IsUniqueViolation_KnownMessages_ShouldReturnTrue(string message)
    {
        var ex = MakeException(message);
        ex.IsUniqueViolation().Should().BeTrue();
    }

    [Fact]
    public void IsUniqueViolation_UnrelatedMessage_ShouldReturnFalse()
    {
        var ex = MakeException("Some random error");
        ex.IsUniqueViolation().Should().BeFalse();
    }

    [Fact]
    public void IsUniqueViolation_NullInnerException_ShouldReturnFalse()
    {
        var ex = new DbUpdateException("outer");
        ex.IsUniqueViolation().Should().BeFalse();
    }

    [Theory]
    [InlineData("23503")]
    [InlineData("violates foreign key constraint")]
    [InlineData("FOREIGN KEY constraint")]
    [InlineData("conflicted with the FOREIGN KEY constraint")]
    public void IsForeignKeyViolation_KnownMessages_ShouldReturnTrue(string message)
    {
        var ex = MakeException(message);
        ex.IsForeignKeyViolation().Should().BeTrue();
    }

    [Fact]
    public void IsForeignKeyViolation_UnrelatedMessage_ShouldReturnFalse()
    {
        var ex = MakeException("table not found");
        ex.IsForeignKeyViolation().Should().BeFalse();
    }

    [Fact]
    public void IsConcurrencyViolation_DbUpdateConcurrencyException_ShouldReturnTrue()
    {
        var ex = new DbUpdateConcurrencyException("concurrency", []);
        ex.IsConcurrencyViolation().Should().BeTrue();
    }

    [Fact]
    public void IsConcurrencyViolation_RegularDbUpdateException_ShouldReturnFalse()
    {
        var ex = new DbUpdateException("regular");
        ex.IsConcurrencyViolation().Should().BeFalse();
    }

    [Fact]
    public void IsConcurrencyViolation_GenericException_ShouldReturnFalse()
    {
        var ex = new InvalidOperationException("not concurrency");
        ex.IsConcurrencyViolation().Should().BeFalse();
    }
}
