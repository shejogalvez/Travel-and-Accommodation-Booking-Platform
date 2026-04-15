using Microsoft.EntityFrameworkCore;
using Moq.EntityFrameworkCore;
using Backend.Db.Models;

namespace Backend.Test.Helpers;

public class MockDb : IDbContextFactory<TravelAndBookingDbContext>
{
    public TravelAndBookingDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TravelAndBookingDbContext>()
            .UseInMemoryDatabase($"InMemoryTestDb-{DateTime.Now.ToFileTimeUtc()}")
            .Options;

        return new TravelAndBookingDbContext(options);
    }
}