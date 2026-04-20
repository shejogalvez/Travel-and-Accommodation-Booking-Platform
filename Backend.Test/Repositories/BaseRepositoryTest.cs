
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Test.Helpers;
using Moq;

namespace Backend.Test.Repositories;

public class BaseRepositoryTest<T> : IDisposable where T : BaseEntity
{
    protected readonly MockDb _mockDbFactory = new();
    // Validator should probably be a mock, or at least be overridable
    protected IRepositoryRequestValidator<T> _validator;
    protected readonly TravelAndBookingDbContext _context;

    public BaseRepositoryTest()
    {
        _context = _mockDbFactory.CreateDbContext();
        _validator = new RepositoryRequestValidator<T>(_context);
    }
    public void Dispose()
    {
        _mockDbFactory.Dispose();
        GC.SuppressFinalize(this);
    }
}