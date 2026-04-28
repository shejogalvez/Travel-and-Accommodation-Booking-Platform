

using System.Data;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Db.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Backend.Db;

public sealed class UnitOfWork(DbFactory dbFactory) : IUnitOfWork
{
    public TravelAndBookingDbContext DbContext { get; private set; } = dbFactory.DbContext;
    private Dictionary<string, object> Repositories { get; } = new Dictionary<string, dynamic>();
    private IDbContextTransaction? _transaction;
    private IsolationLevel? _isolationLevel;

    public async Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await DbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {
            return Error.Failure(500, $"An unexpected error ocurred when saving changes, Error: {e.Message}");
        }
    }

    private async Task StartNewTransactionIfNeeded()
    {
        if (_transaction == null)
        {
            _transaction = _isolationLevel.HasValue
            ? await DbContext.Database.BeginTransactionAsync(_isolationLevel.GetValueOrDefault())
            : await DbContext.Database.BeginTransactionAsync();
        }
    }

    public async Task BeginTransaction(IsolationLevel? isolationLevel = null)
    {
        _isolationLevel = isolationLevel; 
        await StartNewTransactionIfNeeded();
    }

    public async Task<Result> CommitTransaction()
    {
        /*
        do not open transaction here, because if during the request
        nothing was changed(only select queries were run), we don't
        want to open and commit an empty transaction -calling SaveChanges()
        on _transactionProvider will not send any sql to database in such case
        */
        try
        {
            await DbContext.SaveChangesAsync();

            if (_transaction == null) return Result.Success();
            await _transaction.CommitAsync();

            await _transaction.DisposeAsync();
            _transaction = null;
            return Result.Success();
        }
        catch (Exception e)
        {
            return Error.Failure(500, $"An unexpected error ocurred when saving changes, Error: {e.Message}");
        }
    }

    public async Task RollbackTransaction()
    {
        if (_transaction == null) return;

        await _transaction.RollbackAsync();

        await _transaction.DisposeAsync();
        _transaction = null;
    }


    public void Dispose()
    {
        if (DbContext == null)
            return;
        //
        // Close connection
        if (DbContext.Database.GetDbConnection().State == ConnectionState.Open)
        {
            DbContext.Database.GetDbConnection().Close();
        }
        DbContext.Dispose();

        DbContext = null!;
    }

    public IRepository<TEntity> Repository<TEntity>() where TEntity: BaseEntity
    {
        var type = typeof(TEntity);
        var typeName = type.Name;

        lock (Repositories)
        {
            if (Repositories.TryGetValue(typeName, out object? value))
            {
                return (IRepository<TEntity>)value;
            }

            var repository = new Repository<TEntity>(DbContext);

            Repositories.Add(typeName, repository);
            return repository;
        }
    }
}