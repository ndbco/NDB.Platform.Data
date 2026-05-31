using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace NDB.Platform.Ef;

/// <summary>IQueryable extension methods for keyword search.</summary>
public static class QuerySearchExtensions
{
    // Cached Npgsql ILike method reference — resolved once at runtime (provider-agnostic, ADR D-DN-006)
    private static readonly Lazy<MethodInfo?> _ilikeMethod = new(TryGetIlikeMethod);

    // Optional logger for fallback warnings — defaults to NullLogger
    private static ILogger _logger = NullLogger.Instance;

    /// <summary>
    /// Configures the logger used for fallback warnings. Optional — without a logger, fallback events
    /// are silently ignored. Call once at startup if you want to monitor provider fallback behavior.
    /// </summary>
    public static void Configure(ILogger logger) => _logger = logger;

    /// <summary>
    /// Applies keyword search across the specified string fields using <c>ToLowerInvariant + Contains</c>.
    /// Safe for in-memory evaluation — works with unit tests and <c>List.AsQueryable()</c> scenarios.
    /// </summary>
    public static IQueryable<T> ApplySearch<T>(
        this IQueryable<T> query,
        string? keyword,
        IReadOnlySet<string> searchableFields)
    {
        if (string.IsNullOrWhiteSpace(keyword) || searchableFields.Count == 0)
        {
            return query;
        }

        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? combined = null;
        var keywordLower = keyword.ToLowerInvariant();

        foreach (var field in searchableFields)
        {
            var property = typeof(T).GetProperty(field);
            if (property is null || property.PropertyType != typeof(string))
            {
                continue;
            }

            var member = Expression.Property(parameter, property);
            // ToLowerInvariant + Contains — evaluates in-memory, safe for all providers
            var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLowerInvariant), Type.EmptyTypes)!;
            var toLower = Expression.Call(member, toLowerMethod);
            var value = Expression.Constant(keywordLower);
            var containsMethod = typeof(string).GetMethod(
                nameof(string.Contains),
                [typeof(string)])!;
            var contains = Expression.Call(toLower, containsMethod, value);
            combined = combined is null ? contains : Expression.OrElse(combined, contains);
        }

        if (combined is null)
        {
            return query;
        }

        return query.Where(Expression.Lambda<Func<T, bool>>(combined, parameter));
    }

    /// <summary>Applies keyword search across the given field names (params overload).</summary>
    public static IQueryable<T> ApplySearch<T>(
        this IQueryable<T> query,
        string? keyword,
        params string[] searchableFields)
        => query.ApplySearch(keyword, new HashSet<string>(searchableFields));

    /// <summary>
    /// Provider-aware case-insensitive LIKE search on a single string property (ADR D-DN-006).
    /// PostgreSQL uses native ILIKE via Npgsql reflection; SQL Server and InMemory fall back to
    /// <c>EF.Functions.Like</c>. Prefer this over calling <c>EF.Functions.ILike</c> directly
    /// to keep handlers portable across providers.
    /// </summary>
    /// <typeparam name="T">Tipe entity.</typeparam>
    /// <param name="source">Query source.</param>
    /// <param name="selector">Property selector expression (mis. x => x.Username).</param>
    /// <param name="searchTerm">Search term. Null/empty = no filter.</param>
    /// <param name="dbContext">DbContext used to determine the active provider.</param>
    /// <returns>Filtered query.</returns>
    public static IQueryable<T> WhereContainsIgnoreCase<T>(
        this IQueryable<T> source,
        Expression<Func<T, string?>> selector,
        string? searchTerm,
        DbContext dbContext)
    {
        if (string.IsNullOrWhiteSpace(searchTerm)) return source;

        var providerName = dbContext.Database.ProviderName ?? string.Empty;
        var pattern = $"%{EscapeLikePattern(searchTerm)}%";

        if (providerName.Contains("Npgsql", StringComparison.OrdinalIgnoreCase))
        {
            // PostgreSQL: use native ILIKE via Npgsql reflection
            var ilikeMethod = _ilikeMethod.Value;
            if (ilikeMethod is not null)
            {
                return source.Where(BuildIlikeExpression<T>(selector, pattern, ilikeMethod));
            }

            // Npgsql type not resolved at runtime — fall back to LIKE and log a warning
            QuerySearchLogMessages.NpgsqlIlikeFallback(_logger);
        }

        // SQL Server / SQLite / InMemory / others: EF.Functions.Like
        return source.Where(BuildLikeExpression<T>(selector, pattern));
    }

    /// <summary>
    /// Builds an ILIKE expression using reflected Npgsql types (ADR D-DN-006 — keeps the library provider-agnostic).
    /// Produces: <c>x =&gt; x.Prop != null &amp;&amp; NpgsqlDbFunctionsExtensions.ILike(EF.Functions, x.Prop, pattern)</c>
    /// </summary>
    private static Expression<Func<T, bool>> BuildIlikeExpression<T>(
        Expression<Func<T, string?>> selector,
        string pattern,
        MethodInfo ilikeMethod)
    {
        var param = selector.Parameters[0];
        var propAccess = selector.Body;

        // EF.Functions property accessor
        var efFunctionsProp = typeof(EF).GetProperty(nameof(EF.Functions))!;
        var efFunctionsExpr = Expression.Property(null, efFunctionsProp);

        // NpgsqlDbFunctionsExtensions.ILike(EF.Functions, property, pattern)
        var ilikeCall = Expression.Call(
            null,
            ilikeMethod,
            efFunctionsExpr,
            propAccess,
            Expression.Constant(pattern, typeof(string)));

        // Guard null: prop != null AND ILike(...)
        var notNull = Expression.NotEqual(propAccess, Expression.Constant(null, typeof(string)));
        var body = Expression.AndAlso(notNull, ilikeCall);

        return Expression.Lambda<Func<T, bool>>(body, param);
    }

    /// <summary>
    /// Builds an <c>EF.Functions.Like</c> expression for SQL Server, SQLite, and InMemory providers.
    /// Produces: <c>x =&gt; x.Prop != null &amp;&amp; EF.Functions.Like(x.Prop, pattern)</c>
    /// </summary>
    private static Expression<Func<T, bool>> BuildLikeExpression<T>(
        Expression<Func<T, string?>> selector,
        string pattern)
    {
        var param = selector.Parameters[0];
        var propAccess = selector.Body;

        // EF.Functions.Like method
        var efFunctionsProp = typeof(EF).GetProperty(nameof(EF.Functions))!;
        var efFunctionsExpr = Expression.Property(null, efFunctionsProp);
        var likeMethod = typeof(DbFunctionsExtensions).GetMethod(
            nameof(DbFunctionsExtensions.Like),
            [typeof(DbFunctions), typeof(string), typeof(string)])!;

        var likeCall = Expression.Call(
            null,
            likeMethod,
            efFunctionsExpr,
            propAccess,
            Expression.Constant(pattern, typeof(string)));

        // Guard null: prop != null AND Like(...)
        var notNull = Expression.NotEqual(propAccess, Expression.Constant(null, typeof(string)));
        var body = Expression.AndAlso(notNull, likeCall);

        return Expression.Lambda<Func<T, bool>>(body, param);
    }

    /// <summary>
    /// Escapes LIKE/ILIKE wildcard characters (<c>%</c>, <c>_</c>, <c>\</c>)
    /// to prevent search-term injection via user-supplied wildcards.
    /// </summary>
    private static string EscapeLikePattern(string input) =>
        input
            .Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal);

    /// <summary>
    /// Attempts to resolve <c>NpgsqlDbFunctionsExtensions.ILike</c> via reflection.
    /// Returns <c>null</c> if Npgsql is not loaded at runtime.
    /// Called only once via <see cref="Lazy{T}"/> and cached for the lifetime of the process.
    /// </summary>
    private static MethodInfo? TryGetIlikeMethod()
    {
        // Try resolving via assembly-qualified name first
        var npgsqlExtType = Type.GetType(
            "Microsoft.EntityFrameworkCore.NpgsqlDbFunctionsExtensions, Npgsql.EntityFrameworkCore.PostgreSQL",
            throwOnError: false);

        if (npgsqlExtType is null)
        {
            // Fallback: scan all currently loaded assemblies
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType("Microsoft.EntityFrameworkCore.NpgsqlDbFunctionsExtensions");
                if (t is not null)
                {
                    npgsqlExtType = t;
                    break;
                }
            }
        }

        return npgsqlExtType?.GetMethod(
            "ILike",
            BindingFlags.Public | BindingFlags.Static,
            null,
            [typeof(DbFunctions), typeof(string), typeof(string)],
            null);
    }
}
