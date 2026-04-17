using System.Linq.Expressions;

namespace Backend.Db.Repository;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    void Delete(T entity);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetFilteredAsync(params IEnumerable<Expression<Func<T, bool>>> filters);
    Task<List<T>> GetFilteredPaginatedAsync(int count, int lastId, params IEnumerable<Expression<Func<T, bool>>> filters);
    Task<T?> GetByIdAsync(int id);
    Task SaveAsync();
    void Update(T entity);
}