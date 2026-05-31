using System.Linq.Expressions;
using NDB.Platform.Abstraction.Requests;

namespace NDB.Platform.Ef;

/// <summary>IQueryable extension methods for applying <see cref="SortRequest"/> sorting.</summary>
public static class QuerySortExtensions
{
    /// <summary>Applies a single sort to the query. Returns the original query if <paramref name="sort"/> is null or <see cref="SortRequest.SortBy"/> is empty.</summary>
    public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, SortRequest? sort)
    {
        if (sort is null || string.IsNullOrWhiteSpace(sort.SortBy))
        {
            return query;
        }

        var property = typeof(T).GetProperty(sort.SortBy);
        if (property is null)
        {
            return query;
        }

        var parameter = Expression.Parameter(typeof(T), "x");
        var member = Expression.Property(parameter, property);
        var keySelector = Expression.Lambda(member, parameter);
        var methodName = sort.SortDirection == SortDirection.Desc ? "OrderByDescending" : "OrderBy";
        var method = typeof(Queryable).GetMethods()
            .First(m => m.Name == methodName && m.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(T), property.PropertyType);
        return (IQueryable<T>)method.Invoke(null, [query, keySelector])!;
    }

    /// <summary>Applies multiple sorts in sequence. The first sort uses <c>OrderBy</c>; subsequent sorts use <c>ThenBy</c>.</summary>
    public static IQueryable<T> ApplySorts<T>(
        this IQueryable<T> query,
        IEnumerable<SortRequest>? sorts,
        IReadOnlySet<string>? allowedFields = null)
    {
        if (sorts is null)
        {
            return query;
        }

        var first = true;
        foreach (var sort in sorts.Where(s => !string.IsNullOrWhiteSpace(s.SortBy)
            && (allowedFields is null || allowedFields.Contains(s.SortBy!))))
        {
            var property = typeof(T).GetProperty(sort.SortBy!);
            if (property is null)
            {
                continue;
            }

            var parameter = Expression.Parameter(typeof(T), "x");
            var member = Expression.Property(parameter, property);
            var keySelector = Expression.Lambda(member, parameter);
            var methodName = first
                ? (sort.SortDirection == SortDirection.Desc ? "OrderByDescending" : "OrderBy")
                : (sort.SortDirection == SortDirection.Desc ? "ThenByDescending" : "ThenBy");
            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), property.PropertyType);
            query = (IQueryable<T>)method.Invoke(null, [query, keySelector])!;
            first = false;
        }

        return query;
    }
}
