using NDB.Platform.Abstraction.Requests;

namespace NDB.Platform.Ef;

/// <summary>IQueryable extension methods for applying a <see cref="FilterRequest"/> (keyword + field list).</summary>
public static class QueryFilterExtensions
{
    /// <summary>Applies a keyword filter across the specified fields. When no fields are provided, all string properties are searched.</summary>
    public static IQueryable<T> ApplyFilter<T>(this IQueryable<T> query, FilterRequest? filter)
    {
        if (filter is null || string.IsNullOrWhiteSpace(filter.Keyword))
        {
            return query;
        }

        var fields = filter.Fields is not null
            ? new HashSet<string>(filter.Fields)
            : GetDefaultStringFields<T>();

        return query.ApplySearch(filter.Keyword, fields);
    }

    private static HashSet<string> GetDefaultStringFields<T>()
    {
        return typeof(T).GetProperties()
            .Where(p => p.PropertyType == typeof(string))
            .Select(p => p.Name)
            .ToHashSet();
    }
}
