

namespace Backend.Db.Repository;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    void Delete(T entity);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task SaveAsync();
    void Update(T entity);
}