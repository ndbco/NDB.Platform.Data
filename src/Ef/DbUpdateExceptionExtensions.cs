using Microsoft.EntityFrameworkCore;

namespace NDB.Platform.Ef;

/// <summary>
/// Provider-agnostic extension methods for <see cref="DbUpdateException"/>.
/// Uses <c>InnerException.Message</c> pattern matching instead of provider-specific exception types,
/// keeping the library portable across PostgreSQL and SQL Server (ADR D-DN-006).
/// </summary>
public static class DbUpdateExceptionExtensions
{
    /// <summary>
    /// Detects a unique constraint violation.
    /// Matches PostgreSQL error 23505 and SQL Server duplicate key messages.
    /// </summary>
    public static bool IsUniqueViolation(this DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? string.Empty;
        return msg.Contains("23505", StringComparison.Ordinal)
            || msg.Contains("duplicate key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("UNIQUE constraint", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("Violation of UNIQUE KEY", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Detects a foreign key constraint violation.
    /// Matches PostgreSQL error 23503 and SQL Server foreign key messages.
    /// </summary>
    public static bool IsForeignKeyViolation(this DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? string.Empty;
        return msg.Contains("23503", StringComparison.Ordinal)
            || msg.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("REFERENCES", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("conflicted with the FOREIGN KEY", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Detects an optimistic concurrency conflict.
    /// Provider-agnostic — checks the exception type only.
    /// </summary>
    public static bool IsConcurrencyViolation(this Exception ex) =>
        ex is DbUpdateConcurrencyException;
}
