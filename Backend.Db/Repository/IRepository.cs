using System.Linq.Expressions;
using Backend.Db.Models;
using Backend.Db.Utils;

namespace Backend.Db.Repository;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    void Delete(T entity);
    void Update(T entity);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "");
    Task<List<T>> GetPaginatedAsync(
        int count, int lastId,
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "");

    Task<List<T>> GetFilteredPaginatedAsync(int count, int lastId, 
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "",
        params IEnumerable<Expression<Func<T, bool>>> filters);
    Task<T?> GetByIdAsync(int id);
    Task<Result> SaveAsync();
}