using System.Linq.Expressions;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;
using Backend.Db.Utils;
using Backend.Db.Utils.Extensions;

namespace Backend.Db.Repository;

public class Repository<T>(
    TravelAndBookingDbContext context) : IRepository<T> where T : BaseEntity
{
    protected readonly TravelAndBookingDbContext _context = context;
    protected readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }
    
    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
    {
        return _dbSet.FirstOrDefaultAsync(expression);
    }

    public async Task<List<T>> GetAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "")
    {
        return await _dbSet.FilterBy(filter)
            .ApplyOrder(orderBy)
            .IncludeProperties(includeProperties)
            .ToListAsync();
    }

    public async Task<List<T>> GetPaginatedAsync(int count, int lastId, 
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "")
    {
        var nextPage = await _dbSet
            .FilterBy(filter)
            .ApplyOrder(orderBy)
            .IncludeProperties(includeProperties)
            .GetPaginated(count, lastId)
            .ToListAsync();
            
        return nextPage;
    }

    public async Task<List<T>> GetFilteredPaginatedAsync(int count, int lastId, 
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "",
        params IEnumerable<Expression<Func<T, bool>>> filters)
    {
        var nextPage = await _dbSet
            .FilterByMany(filters)
            .ApplyOrder(orderBy)
            .IncludeProperties(includeProperties)
            .GetPaginated(count, lastId)
            .ToListAsync();
            
        return nextPage;
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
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