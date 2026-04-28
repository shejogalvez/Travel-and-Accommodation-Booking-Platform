using System.Data;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Db.Utils;
using Microsoft.EntityFrameworkCore;
 
namespace Backend.Db
{
	public interface IUnitOfWork : IDisposable
	{
    	TravelAndBookingDbContext DbContext { get; }
 
    	/// <summary>
    	/// Get repository instance of an entity inside UnitOfWork scope
    	/// </summary>
    	/// <typeparam name="T"></typeparam>
    	/// <returns></returns>
    	IRepository<T> Repository<T>() where T: BaseEntity;
    	/// <summary>
    	/// Saves changes to database, previously opening a transaction
    	/// only when none exists. The transaction is opened with isolation
    	/// level set in Unit of Work before calling this method.
    	/// </summary>
    	Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken = default);
    	Task BeginTransaction(IsolationLevel? isolationLevel = null);
 
    	/// <summary>
    	/// Commits the current transaction (does nothing when none exists).
    	/// </summary>
    	Task<Result> CommitTransaction();
 
    	/// <summary>
    	/// Rolls back the current transaction (does nothing when none exists).
    	/// </summary>
    	Task RollbackTransaction();
	}
}