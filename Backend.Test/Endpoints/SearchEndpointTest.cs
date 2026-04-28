using Backend.Db;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Test.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Backend.Endpoints;
using System.Net.Http.Json;
using Moq;
using Microsoft.Extensions.Logging;
using Backend.Test.Repositories;
using Backend.Utils;

namespace Backend.Test.Endpointsd;

public sealed class SearchEndpointTest : BaseRepositoryTest<Hotel>
{
    private readonly HotelRepository _repository;
    private readonly HotelEndpoints _controller;
    private Mock<IRandomGenerator> _mockRandomGenerator = new ();
    private IRandomGenerator Random => _mockRandomGenerator.Object;

    public SearchEndpointTest()
    {
        _repository = new HotelRepository(_context);
        _controller = new HotelEndpoints(_repository);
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
        // Arrange 
        HotelSearchRequest request = new()
        {
            SearchInput = "Grand"
        };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Grand Hotel NY", result.First().Name);
    }

    [Fact]
    public async Task SearchHotels_ByCityName_ReturnsMatchingHotels()
    {
        // Arrange 
        HotelSearchRequest request = new()
        {
            SearchInput = "New York"
        };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Equal(4, result.Count()); // Assuming 4 hotels in NY
    }

    [Fact]
    public async Task SearchHotels_WithAvailabilityFilter_ReturnsAvailableHotels()
    {
        // Arrange 
        HotelSearchRequest request = new()
        {
            SearchInput = "New York",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(4),
            Rooms = 1,
            Adults = 4
        };

        // Act
        var response = await _controller.SearchHotels(
            
            request: request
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
        // Arrange 
        HotelSearchRequest request = new()
        {
            PriceFrom = 50,
            PriceTo = 150
        };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        // All returned hotels should have rooms in price range
        Assert.True(result.Any());
    }

    [Fact]
    public async Task SearchHotels_WithPagination_ReturnsNextPage()
    {
        // Arrange 
        HotelSearchRequest request = new()
        {
            Count = 5
        };

        // First page
        var response1 = await _controller.SearchHotels(request);
        var result1 = response1.Value;
        Assert.Equal(5, result1!.Count());

        // Second page
        var request2 = request with {LastHotelId = result1!.Last().Id}; 

        var response2 = await _controller.SearchHotels(request2);
        var result2 = response2.Value;
        Assert.All(result2!, x => Assert.True(x.Id > 5) );
    }

    [Fact]
    public async Task SearchHotels_WithTooLowPrice_ReturnsEmpty()
    {
        // Arrange 
        HotelSearchRequest request = new()
        {
            PriceTo = 1
        };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchHotels_WithTooHighPrice_ReturnsEmpty()
    {
        // Arrange 
        HotelSearchRequest request = new()
        {
            PriceFrom = 999999999
        };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchHotels_WithFullyBookedRooms_ReturnsEmpty()
    {
        // Arrange 
        var user = _context.Users.First();
        foreach (var room in _context.Rooms)
        {
            var booking = new Booking { 
                UserId = user.Id,
                CheckIn = DateTime.UtcNow.AddDays(-1),
                CheckOut = DateTime.UtcNow.AddDays(2),
                ConfirmationNumber=Guid.NewGuid().ToString(),
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            _context.BookingItems.Add(new BookingItem { Booking = booking, RoomId = room.Id });
            await _context.SaveChangesAsync();
        }
        HotelSearchRequest request = new () { CheckInDate = DateTime.UtcNow, CheckOutDate = DateTime.Now.AddDays(1) };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchHotels_WithTooManyChildren_ReturnsEmpty()
    {
        // Arrange 
        HotelSearchRequest request = new () { Children = 100 };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchHotels_WithDefaultParameters_ReturnsResults()
    {
        // Arrange 
        HotelSearchRequest request = new ();

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.True(result.Any());
    }

    [Fact]
    public async Task SearchHotels_ReturnsCity()
    {
        // Arrange 
        HotelSearchRequest request = new () { SearchInput = "Tokyo" };

        // Act
        var response = await _controller.SearchHotels(request);

        // Assert
        var result = response.Value;
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        var hotel = result.First();
        Assert.Contains("Tokyo", hotel.Location);
    }

    [Fact]
    public async Task FeaturedHotels_WithValidParameters_ReturnCorrectResult()
    {
        // Arrange
        _mockRandomGenerator.Setup(x => x.NextInt(3, 5)).Returns(1).Verifiable();

        // Act
        var response = await _controller.FeaturedHotels(Random);

        // Assert
        _mockRandomGenerator.Verify();
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Single(result);
        var hotel = result.First();
        Assert.NotEqual(0, hotel.Id);
        Assert.NotNull(hotel.Name);
        Assert.NotNull(hotel.ThumbnailUrl);
        Assert.NotNull(hotel.Location);
        Assert.NotEqual(0, hotel.StarRating);
        Assert.NotEqual(0, hotel.OriginalPrice);
        Assert.NotEqual(0, hotel.DiscountedPrice);
        Assert.Equal(200, hotel.OriginalPrice);
    }

    [Fact]
    public async Task RecentlyVisitedHotels_WithValidParameters_ReturnCorrectResult()
    {
        // Arrange
        _mockRandomGenerator.Setup(x => x.NextInt(3, 5)).Returns(5).Verifiable();
        var userId = _context.Users.First().Id;

        // Act
        var response = await _controller.RecentlyVisitedHotels(Random, userId);

        // Assert
        _mockRandomGenerator.Verify();
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        var hotel = result.FirstOrDefault(hotel => hotel.Name == "Grand Hotel NY");
        Assert.NotNull(hotel);
    }

    [Fact]
    public async Task MostVisitedHotels_WithValidParameters_ReturnCorrectResult()
    {

        // Act
        var response = await _controller.TrendingHotels();

        // Assert
        _mockRandomGenerator.Verify();
        var result = response.Value;
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        var hotel1 = result.FirstOrDefault(hotel => hotel.Name == "Grand Hotel NY");
        Assert.NotNull(hotel1);
        var hotel2 = result.FirstOrDefault(hotel => hotel.Name == "Luxury Paris");
        Assert.NotNull(hotel2);
    }
}