using Microsoft.EntityFrameworkCore;
using NDB.Platform.Abstraction;
using NDB.Platform.Abstraction.Requests;

namespace NDB.Platform.Ef;

/// <summary>IQueryable extension methods for pagination, returning <see cref="PagedResult{TDto}"/> and <see cref="ListResult{TDto}"/> results.</summary>
public static class PagingExtensions
{
    /// <summary>Paginates the query and projects each entity using the given selector.</summary>
    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> query,
        PagingRequest paging,
        Func<TEntity, TDto> selector,
        CancellationToken ct = default)
        where TEntity : class
    {
        var totalItems = await query.CountAsync(ct);
        var entities = await query
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(ct);
        var items = entities.Select(selector).ToList();
        return PagedResult<TDto>.Success(items, paging.Page, paging.PageSize, totalItems);
    }

    /// <summary>Paginates the query and returns entities without any projection.</summary>
    public static async Task<PagedResult<TEntity>> ToPagedResultAsync<TEntity>(
        this IQueryable<TEntity> query,
        PagingRequest paging,
        CancellationToken ct = default)
        where TEntity : class
    {
        var totalItems = await query.CountAsync(ct);
        var items = await query
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(ct);
        return PagedResult<TEntity>.Success(items, paging.Page, paging.PageSize, totalItems);
    }

    /// <summary>Fetches all matching entities and projects each one using the given selector.</summary>
    public static async Task<ListResult<TDto>> ToListResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> query,
        Func<TEntity, TDto> selector,
        CancellationToken ct = default)
        where TEntity : class
    {
        var entities = await query.ToListAsync(ct);
        var items = entities.Select(selector).ToList();
        return ListResult<TDto>.Success(items);
    }

    /// <summary>Fetches all matching entities without any projection.</summary>
    public static async Task<ListResult<TEntity>> ToListResultAsync<TEntity>(
        this IQueryable<TEntity> query,
        CancellationToken ct = default)
        where TEntity : class
    {
        var items = await query.ToListAsync(ct);
        return ListResult<TEntity>.Success(items);
    }
}
