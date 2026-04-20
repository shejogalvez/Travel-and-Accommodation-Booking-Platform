using System.Linq.Expressions;
using Backend.Db.Utils;

namespace Backend.Db.Repository;

public interface IRepository<T> where T : class
{
    Task<Result> AddAsync(T entity);
    Result Delete(T entity);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetFilteredAsync(params IEnumerable<Expression<Func<T, bool>>> filters);
    Task<List<T>> GetFilteredPaginatedAsync(int count, int lastId, params IEnumerable<Expression<Func<T, bool>>> filters);
    Task<T?> GetByIdAsync(int id);
    Task<Result> SaveAsync();
    Result Update(T entity);
}