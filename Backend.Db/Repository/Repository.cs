using System.Linq.Expressions;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Repository;

public class Repository<T>(TravelAndBookingDbContext context) : IRepository<T> where T : class
{
    protected readonly TravelAndBookingDbContext _context = context;
    protected readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}

public class UserRepository2(TravelAndBookingDbContext context) : Repository<User>(context);