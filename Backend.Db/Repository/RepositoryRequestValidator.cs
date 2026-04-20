using Backend.Db.Models;
using Backend.Db.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Backend.Db.Repository;

public interface IRepositoryRequestValidator<T>
{
    public Result ValidateAdd(T entity);
    public Result ValidateUpdate(T entity);
    public Result ValidateDelete(T entity);
}

public class RepositoryRequestValidator<T>(TravelAndBookingDbContext context) : IRepositoryRequestValidator<T> where T : BaseEntity
{   
    private readonly DbSet<T> dbSet = context.Set<T>();
    public virtual Result ValidateAdd(T entity)
    {
        return Result.Success();
    }

    public virtual Result ValidateDelete(T entity)
    {
        if (entity.Id > 0 && dbSet.Find(entity.Id) != null)
        {
            return Result.Success();
        }
        return Error.NotFound($"Can't delete nonexistant {nameof(T)}");
    }

    public virtual Result ValidateUpdate(T entity)
    {
        if (entity.Id > 0 && dbSet.Find(entity.Id) != null)
        {
            return Result.Success();
        }
        return Error.NotFound($"Can't find {nameof(T)} with id: {entity.Id}");
    }
}
