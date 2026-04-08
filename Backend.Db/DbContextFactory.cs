using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Backend.Db;

public class DbContextFactory : IDesignTimeDbContextFactory<TravelAndBookingDbContext>
{
    public TravelAndBookingDbContext CreateDbContext(string[] args)
    {
        // Gets connection string from command args or from enviroment variables
        string? ConnectionString = args.ElementAtOrDefault(0) ?? Environment.GetEnvironmentVariable("ConnectionStrings__TravelAndBookingDbContextConnection");

        // If Connection string is null it uses the one passed with the --connection option
        var optionsBuilder = new DbContextOptionsBuilder<TravelAndBookingDbContext>()
        .UseSqlServer(ConnectionString);

        return new TravelAndBookingDbContext(optionsBuilder.Options);
    }
}