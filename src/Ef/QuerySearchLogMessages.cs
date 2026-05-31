using Microsoft.Extensions.Logging;

namespace NDB.Platform.Ef;

/// <summary><see cref="LoggerMessage"/> delegates for <see cref="QuerySearchExtensions"/> (CA1848 compliance).</summary>
internal static partial class QuerySearchLogMessages
{
    [LoggerMessage(
        EventId = 8001,
        Level = LogLevel.Warning,
        Message = "WhereContainsIgnoreCase: Npgsql ILike method not found via reflection. " +
                  "Falling back to EF.Functions.Like (not case-insensitive on all collations). " +
                  "Ensure Npgsql.EntityFrameworkCore.PostgreSQL is loaded in the consuming project.")]
    internal static partial void NpgsqlIlikeFallback(ILogger logger);
}
