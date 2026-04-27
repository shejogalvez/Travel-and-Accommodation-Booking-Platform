using Backend.Auth;
using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Backend.Utils.Extensions;

public static class SeedDbExtensions
{
    /// <summary>
    /// Creates database if not exists and apply migrations if Db is not up to date
    /// </summary>
    /// <param name="app">Application builder</param>
    /// <returns>If database was created</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static async Task ApplyMigrations(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TravelAndBookingDbContext>();
        await context.Database.MigrateAsync();
    }

    /// <summary>
    /// Creates a initial admin user when the app is first launched based on Enviroment configuration
    /// </summary>
    /// <param name="app">Application builder</param>
    public static async Task SeedInitialUsers(this IHost app)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var sp = scope.ServiceProvider;
            var seedService = sp.GetService<SeedInitialUserService>();
            if (seedService is not null)
            {
                await seedService.CreateInitialAdmin();
            }
        }
        catch(Exception ex)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding User data.");

        }
        
    }
    /// <summary>
    /// Helper method to make integration and functional tests in development
    /// Creates mock data when the app is launched and the db is yet to be created
    /// </summary>
    /// <param name="app">Application builder</param>
    public static async Task UseDbSeeding(this IHost app)
    {
        using var serviceScope = app.Services.CreateScope();
        var logger = serviceScope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            var context = serviceScope.ServiceProvider.GetRequiredService<TravelAndBookingDbContext>();
            if (!context.Hotels.Any())
            {
                await SeedHotelData(context);
                logger.LogInformation("Hotels and Booking data was created");
            }
        }
        catch(Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding Hotels and Booking data.");

        }
    }

    private async static Task SeedHotelData(TravelAndBookingDbContext context)
    {
        
        // Create cities
        var newYork = new City { Name = "New York", Country = "USA", PostOffice = "10001" };
        var paris = new City { Name = "Paris", Country = "France", PostOffice = "75001" };
        var tokyo = new City { Name = "Tokyo", Country = "Japan", PostOffice = "100-0001" };
        context.Cities.AddRange(newYork, paris, tokyo);

        // Create hotels
        var hotels = new List<Hotel>
        {
            new Hotel { Name = "Grand Hotel NY", City = newYork, StarRating = 5, ThumbnailImage = "image1.jpg" },
            new Hotel { Name = "Luxury Paris", City = paris, StarRating = 4, ThumbnailImage = "image2.jpg" },
            new Hotel { Name = "Tokyo Inn", City = tokyo, StarRating = 3, ThumbnailImage = "image3.jpg" },
            new Hotel { Name = "NY Plaza", City = newYork, StarRating = 4, ThumbnailImage = "image4.jpg" },
            new Hotel { Name = "Paris View", City = paris, StarRating = 5, ThumbnailImage = "image5.jpg" },
            new Hotel { Name = "Tokyo Tower", City = tokyo, StarRating = 4, ThumbnailImage = "image6.jpg" },
            new Hotel { Name = "Manhattan Suites", City = newYork, StarRating = 3, ThumbnailImage = "image7.jpg" },
            new Hotel { Name = "Eiffel Hotel", City = paris, StarRating = 3, ThumbnailImage = "image8.jpg" },
            new Hotel { Name = "Sakura Hotel", City = tokyo, StarRating = 5, ThumbnailImage = "image9.jpg" },
            new Hotel { Name = "Brooklyn Bridge", City = newYork, StarRating = 4, ThumbnailImage = "image10.jpg" },
            new Hotel { Name = "Seine Side", City = paris, StarRating = 4, ThumbnailImage = "image11.jpg" },
            new Hotel { Name = "Mount Fuji View", City = tokyo, StarRating = 3, ThumbnailImage = "image12.jpg" }
        };
        context.Hotels.AddRange(hotels);

        // Create rooms for each hotel
        var rooms = new List<Room>();
        foreach (var hotel in hotels)
        {
            rooms.AddRange(new[]
            {
                new Room { Hotel = hotel, CapacityAdults = 2, CapacityChildren = 0, Price = 100, DiscountPercentage = 0 , Number = "Room 1" },
                new Room { Hotel = hotel, CapacityAdults = 4, CapacityChildren = 2, Price = 200, DiscountPercentage = 0.1m , Number = "Room 2" },
                new Room { Hotel = hotel, CapacityAdults = 1, CapacityChildren = 0, Price = 50, DiscountPercentage = 0, Number = "Room 3" }
            });
        }
        context.Rooms.AddRange(rooms);

        // Create some bookings to test availability
        var user = new User { Username = "testuser", Email = "test@example.com", HashedPassword = "hash" };
        context.Users.Add(user);

        var booking1 = new Booking { User = user, CheckIn = DateTime.UtcNow.AddDays(9), CheckOut = DateTime.UtcNow.AddDays(12), ConfirmationNumber="0" };
        var booking2 = new Booking { User = user, CheckIn = DateTime.UtcNow.AddDays(15), CheckOut = DateTime.UtcNow.AddDays(17), ConfirmationNumber="1" };
        context.Bookings.AddRange(booking1, booking2);

        // Add booking items
        var room1 = rooms.First(r => r.Hotel.Name == "Grand Hotel NY" && r.Number == "Room 2");
        var room2 = rooms.First(r => r.Hotel.Name == "Luxury Paris");
        context.BookingItems.AddRange(
            new BookingItem { Booking = booking1, Room = room1 },
            new BookingItem { Booking = booking2, Room = room2 }
        );
        await context.SaveChangesAsync();
    }
}