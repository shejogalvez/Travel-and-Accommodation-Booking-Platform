using Microsoft.EntityFrameworkCore;
using Moq.EntityFrameworkCore;
using Backend.Db.Models;
using Microsoft.Data.Sqlite;

namespace Backend.Test.Helpers;

public class MockDb : IDbContextFactory<TravelAndBookingDbContext>, IDisposable
{
    private readonly SqliteConnection connection;
    private readonly DbContextOptions<TravelAndBookingDbContext> options;
    private readonly string Id = Guid.NewGuid().ToString();
    public MockDb()
    {
        
        connection = new SqliteConnection($"DataSource={Id};mode=memory;cache=shared");
        connection.Open();
        options = new DbContextOptionsBuilder<TravelAndBookingDbContext>()
            .UseSqlite(connection)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .EnableSensitiveDataLogging()
            .Options;
        var context = new TravelAndBookingDbContext(options);
        context.Database.EnsureCreated();
    }

    public TravelAndBookingDbContext CreateDbContext() => new(options);

    public void Dispose()
    {
        connection.Close();
        GC.SuppressFinalize(this);
    }
}