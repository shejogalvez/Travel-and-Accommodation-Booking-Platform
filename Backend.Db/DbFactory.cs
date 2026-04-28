using System;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;
 
namespace Backend.Db;

public sealed class DbFactory(Func<TravelAndBookingDbContext> dbContextFactory) : IDisposable
{
    private bool _disposed;
    private readonly Func<TravelAndBookingDbContext> _instanceFunc = dbContextFactory;
    private TravelAndBookingDbContext? _dbContext;
    public TravelAndBookingDbContext DbContext => _dbContext ??= _instanceFunc.Invoke();

    public void Dispose()
    {
        if (!_disposed && _dbContext != null)
        {
            _disposed = true;
            _dbContext.Dispose();
        }
    }
}
