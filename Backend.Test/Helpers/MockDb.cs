using Microsoft.EntityFrameworkCore;
using Moq.EntityFrameworkCore;
using Backend.Db.Models;
using Microsoft.Data.Sqlite;

namespace Backend.Test.Helpers;

public class MockDb : IDbContextFactory<TravelAndBookingDbContext>
{
    public TravelAndBookingDbContext CreateDbContext()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<TravelAndBookingDbContext>()
            .UseSqlite(connection)
            .Options;
        
        var context = new TravelAndBookingDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}