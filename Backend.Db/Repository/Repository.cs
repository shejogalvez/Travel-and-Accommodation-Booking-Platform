using System.Linq.Expressions;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Backend.Db.Utils;

namespace Backend.Db.Repository;

public class Repository<T>(
    TravelAndBookingDbContext context, 
    IRepositoryRequestValidator<T> validator) : IRepository<T> where T : BaseEntity
{
    protected readonly TravelAndBookingDbContext _context = context;
    private readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<List<T>> GetFilteredAsync(params IEnumerable<Expression<Func<T, bool>>> filters)
    {
        return await _dbSet.FilterBy(filters).ToListAsync();
    }

    public async Task<List<T>> GetFilteredPaginatedAsync(int count, int lastId, params IEnumerable<Expression<Func<T, bool>>> filters)
    {
        var nextPage = await _dbSet
            .FilterBy(filters)
            .GetPaginated(count, lastId)
            .ToListAsync();
            
        return nextPage;
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<Result> AddAsync(T entity)
    {
        var result = validator.ValidateAdd(entity);
        if (result.IsSuccess)
        {
            await _dbSet.AddAsync(entity);
        }
        return result;
    }

    public Result Update(T entity)
    {
        var result = validator.ValidateUpdate(entity);
        if (result.IsSuccess)
        {
            _dbSet.Update(entity);
        }
        return result;
    }

    public Result Delete(T entity)
    {
        var result = validator.ValidateDelete(entity);
        if (result.IsSuccess)
        {
            _dbSet.Remove(entity);
        }
        return result;
    }

    public async Task<Result> SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception e)
        {
            var error = Error.Failure(500, $"An unexpected error ocurred when saving changes, Error: {e.Message}");
            return Result.Failure(error);
        }
    }
}

public static class RepositoryExtensionMethods
{
    

    public static IQueryable<T> FilterBy<T>(this IQueryable<T> dbSet, params IEnumerable<Expression<Func<T, bool>>> filters)
    {
        IQueryable<T> filteredDbSet = dbSet;
        foreach (var filter in filters)
        {
            filteredDbSet = filteredDbSet.Where(filter);
        }
        return filteredDbSet;
    }

    public static IQueryable<T> GetPaginated<T>(this IQueryable<T> dbSet, int count, int lastId) where T : BaseEntity
    {
        var nextPage = dbSet
            .OrderBy(b => b.Id)
            .Where(b => b.Id > lastId)
            .Take(count);
        return nextPage;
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