using Backend.Db;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Test.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Backend.Endpoints;
using System.Net.Http.Json;

namespace Backend.Test.Endpointsd;

public class SearchEndpointTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly MockDb _mockDbFactory = new();
    private readonly TravelAndBookingDbContext _context;
    private readonly HotelRepository _repository;

    public SearchEndpointTest()
    {
        _context = _mockDbFactory.CreateDbContext();
        _repository = new HotelRepository(_context);
        SeedData();
    }

    private void SeedData()
    {
        SeedDatabaseAsync(_context).GetAwaiter().GetResult();
    }

    private static async Task SeedDatabaseAsync(TravelAndBookingDbContext context)
    {
        // Create cities
        var newYork = new City { Name = "New York", Country = "USA", PostOffice = "10001" };
        var paris = new City { Name = "Paris", Country = "France", PostOffice = "75001" };
        var tokyo = new City { Name = "Tokyo", Country = "Japan", PostOffice = "100-0001" };
        context.Cities.AddRange(newYork, paris, tokyo);
        await context.SaveChangesAsync();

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
        await context.SaveChangesAsync();

        // Create rooms for each hotel
        var rooms = new List<Room>();
        foreach (var hotel in hotels)
        {
            rooms.AddRange(new[]
            {
                new Room { Hotel = hotel, CapacityAdults = 2, CapacityChildren = 0, Price = 100, DiscountPercentage = 0 , Number = "125"},
                new Room { Hotel = hotel, CapacityAdults = 4, CapacityChildren = 2, Price = 200, DiscountPercentage = 0.1m , Number = "124"},
                new Room { Hotel = hotel, CapacityAdults = 1, CapacityChildren = 0, Price = 50, DiscountPercentage = 0, Number = "126" }
            });
        }
        context.Rooms.AddRange(rooms);
        await context.SaveChangesAsync();

        // Create some bookings to test availability
        var user = new User { Username = "testuser", Email = "test@example.com", HashedPassword = "hash" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var booking1 = new Booking { User = user, CheckIn = DateTime.UtcNow.AddDays(-1), CheckOut = DateTime.UtcNow.AddDays(2), ConfirmationNumber="0" };
        var booking2 = new Booking { User = user, CheckIn = DateTime.UtcNow.AddDays(5), CheckOut = DateTime.UtcNow.AddDays(7), ConfirmationNumber="1" };
        context.Bookings.AddRange(booking1, booking2);
        await context.SaveChangesAsync();

        // Add booking items
        var room1 = rooms.First(r => r.Hotel.Name == "Grand Hotel NY" && r.Number == "124");
        var room2 = rooms.First(r => r.Hotel.Name == "Luxury Paris");
        context.BookingItems.AddRange(
            new BookingItem { Booking = booking1, Room = room1 },
            new BookingItem { Booking = booking2, Room = room2 }
        );
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task SearchHotels_ByHotelName_ReturnsMatchingHotels()
    {

        // Act
        var response = await HotelEndpoints.SearchHotels(repository: _repository, searchInput:"Grand");

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Grand Hotel NY", result.First().Name);
    }

    [Fact]
    public async Task SearchHotels_ByCityName_ReturnsMatchingHotels()
    {

        // Act
        var response = await HotelEndpoints.SearchHotels(repository: _repository, searchInput:"New York");

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Equal(4, result.Count()); // Assuming 4 hotels in NY
    }

    [Fact]
    public async Task SearchHotels_WithAvailabilityFilter_ReturnsAvailableHotels()
    {
        // Arrange
        var checkIn = DateTime.UtcNow.AddDays(1);
        var checkOut = DateTime.UtcNow.AddDays(4);

        // Act
        var response = await HotelEndpoints.SearchHotels(
            repository: _repository, 
            searchInput:"New York",
            checkInDate: checkIn,
            checkOutDate: checkOut,
            rooms: 1,
            adults: 4
        );

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        // There is 1 hotel with the room that meets capacity booked
        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task SearchHotels_WithPriceFilter_ReturnsHotelsInRange()
    {

        // Act
        var response = await HotelEndpoints.SearchHotels(repository: _repository, priceFrom: 50, priceTo:150);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        // All returned hotels should have rooms in price range
        Assert.True(result.Any());
    }

    [Fact]
    public async Task SearchHotels_WithPagination_ReturnsNextPage()
    {
        // First page
        var response1 = await HotelEndpoints.SearchHotels(repository: _repository, count: 5);
        var result1 = response1.Value;
        Assert.Equal(5, result1!.Count());

        // Second page
        var lastId = result1!.Last().Id; 

        var response2 = await HotelEndpoints.SearchHotels(repository: _repository, count: 5, lastHotelId: 5);
        var result2 = response2.Value;
        Assert.All(result2!, x => Assert.True(x.Id > 5) );
    }

    [Fact]
    public async Task SearchHotels_WithDefaultParameters_ReturnsResults()
    {
        // Act
        var response = await HotelEndpoints.SearchHotels(repository: _repository);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.True(result.Any());
    }
}