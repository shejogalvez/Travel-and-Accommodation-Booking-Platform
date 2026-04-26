using System.Linq.Expressions;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Utils.Extensions;

public static class RepositoryExtensionMethods
{
    public static IQueryable<T> FilterByMany<T>(this IQueryable<T> query, params IEnumerable<Expression<Func<T, bool>>> filters)
    {
        IQueryable<T> filteredDbSet = query;
        foreach (var filter in filters)
        {
            filteredDbSet = filteredDbSet.Where(filter);
        }
        return filteredDbSet;
    }
    public static IQueryable<T> FilterBy<T>(this IQueryable<T> query, Expression<Func<T, bool>>? filter)
    {
        if (filter is not null)
        {
            query = query.Where(filter);
        }
        return query;
    }
    public static IQueryable<T> ApplyOrder<T>(this IQueryable<T> query, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy)
    {
        if (orderBy is not null)
        {
            query = orderBy(query);
        }
        return query;
    }

    public static IQueryable<T> GetPaginated<T>(
        this IQueryable<T> query,
        int count, int lastId) where T : BaseEntity
    {
        var nextPage = query
            .Where(x => x.Id > lastId)
            .OrderBy(x => x.Id)
            .Take(count);
        return nextPage;
    }

    public static IQueryable<T> IncludeProperties<T>(
        this IQueryable<T> query,
        string includeProperties) where T : class
    {
        foreach (var includeProperty in includeProperties.Split
                (',', StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }
        return query;
    }

    public static IQueryable<TEntity> IncludeIf<TEntity, TProperty>(
        this IQueryable<TEntity> source,
        Expression<Func<TEntity, TProperty>> navigationPropertyPath,
        bool condition)
        where TEntity : class
    {
        return condition ? source.Include(navigationPropertyPath) : source;
    }
}