using Backend.Db;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Db.Utils;
using Backend.ECommerce;
using Moq;
using System.Data;
using System.Linq.Expressions;

namespace Backend.Test.Services;

public class BookingServiceTest
{
    private readonly Mock<IUnitOfWork> mockUnitOfWork;
    private readonly Mock<IRepository<Booking>> mockBookingRepository;
    private readonly Mock<IRepository<Room>> mockRoomRepository;
    private readonly BookingService bookingService;

    public BookingServiceTest()
    {
        mockUnitOfWork = new Mock<IUnitOfWork>();
        mockBookingRepository = new Mock<IRepository<Booking>>();
        mockRoomRepository = new Mock<IRepository<Room>>();
        
        mockUnitOfWork
            .Setup(u => u.Repository<Booking>())
            .Returns(mockBookingRepository.Object);
        
        mockUnitOfWork
            .Setup(u => u.Repository<Room>())
            .Returns(mockRoomRepository.Object);

        bookingService = new BookingService(mockUnitOfWork.Object);
    }

    [Fact]
    public async Task CreateBooking_WithValidCartAndAvailableRooms_ReturnsSuccessfulResult()
    {
        // Arrange
        var userId = 1;
        var roomId = 10;
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);
        
        var cart = new ShoppingCart
        {
            Id = 1,
            UserId = userId,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    RoomId = roomId,
                    UnitPrice = 100m,
                    Discount = 10m
                }
            }
        };

        var room = new Room
        {
            Id = roomId,
            Number = "101",
            Price = 100m,
            CapacityAdults = 2,
            CapacityChildren = 1,
            DiscountPercentage = 0.1m,
            BookingItems = new List<BookingItem>()
        };

        mockRoomRepository
            .Setup(r => r.GetByIdAsync(roomId))
            .ReturnsAsync(room);

        mockRoomRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Room, bool>>>()))
            .ReturnsAsync(room);

        mockBookingRepository
            .Setup(r => r.AddAsync(It.IsAny<Booking>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork
            .Setup(u => u.BeginTransaction(It.IsAny<IsolationLevel>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork
            .Setup(u => u.CommitTransaction())
            .ReturnsAsync(Result.Success());

        // Act
        var result = await bookingService.CreateBooking(cart);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(userId, result.Value.UserId);
        Assert.Equal(checkInDate, result.Value.CheckIn);
        Assert.Equal(checkOutDate, result.Value.CheckOut);
        Assert.Equal(90m, result.Value.TotalPrice); // 100 - 10 = 90
        Assert.NotEmpty(result.Value.ConfirmationNumber);
        
        mockBookingRepository.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Once);
        mockUnitOfWork.Verify(u => u.CommitTransaction(), Times.Once);
    }

    [Fact]
    public async Task CreateBooking_WithNonExistentRoom_ReturnsNotFoundError()
    {
        // Arrange
        var userId = 1;
        var roomId = 999;
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);
        
        var cart = new ShoppingCart
        {
            Id = 1,
            UserId = userId,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    RoomId = roomId,
                    UnitPrice = 100m,
                    Discount = 10m
                }
            }
        };

        mockRoomRepository
            .Setup(r => r.GetByIdAsync(roomId))
            .ReturnsAsync((Room)null!);

        // Act
        var result = await bookingService.CreateBooking(cart);

        // Assert
        Assert.True(result.IsFailure);
        Assert.NotNull(result.Error);
        Assert.Contains($"Rooms with id's: [{roomId}]", result.Error.Description);
        Assert.Contains("were not found", result.Error.Description);
        
        mockUnitOfWork.Verify(u => u.BeginTransaction(It.IsAny<IsolationLevel>()), Times.Never);
        mockUnitOfWork.Verify(u => u.CommitTransaction(), Times.Never);
    }

    [Fact]
    public async Task CreateBooking_WithAlreadyBookedRoom_ReturnsConflictError()
    {
        // Arrange
        var userId = 1;
        var roomId = 10;
        var checkInDate = DateTime.UtcNow.AddDays(5);
        var checkOutDate = DateTime.UtcNow.AddDays(7);
        
        var cart = new ShoppingCart
        {
            Id = 1,
            UserId = userId,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    RoomId = roomId,
                    UnitPrice = 100m,
                    Discount = 10m
                }
            }
        };

        var room = new Room
        {
            Id = roomId,
            Number = "101",
            Price = 100m,
            CapacityAdults = 2,
            CapacityChildren = 1,
            DiscountPercentage = 0.1m,
            BookingItems = new List<BookingItem>()
        };

        // Room exists but will return null when checking availability
        mockRoomRepository
            .Setup(r => r.GetByIdAsync(roomId))
            .ReturnsAsync(room);

        mockRoomRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Room, bool>>>()))
            .ReturnsAsync((Room)null!);

        mockUnitOfWork
            .Setup(u => u.BeginTransaction(It.IsAny<IsolationLevel>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork
            .Setup(u => u.RollbackTransaction())
            .Returns(Task.CompletedTask);

        // Act
        var result = await bookingService.CreateBooking(cart);

        // Assert
        Assert.True(result.IsFailure);
        Assert.NotNull(result.Error);
        Assert.Contains("already booked", result.Error.Description);
        
        mockUnitOfWork.Verify(u => u.RollbackTransaction(), Times.Once);
        mockUnitOfWork.Verify(u => u.CommitTransaction(), Times.Never);
    }

    [Fact]
    public async Task CreateBooking_WithMultipleRooms_CreatesBookingWithAllItems()
    {
        // Arrange
        var userId = 1;
        var room1Id = 10;
        var room2Id = 20;
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);
        
        var cart = new ShoppingCart
        {
            Id = 1,
            UserId = userId,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    RoomId = room1Id,
                    UnitPrice = 100m,
                    Discount = 10m
                },
                new CartItem
                {
                    RoomId = room2Id,
                    UnitPrice = 150m,
                    Discount = 15m
                }
            }
        };

        var room1 = new Room
        {
            Id = room1Id,
            Number = "101",
            Price = 100m,
            CapacityAdults = 2,
            CapacityChildren = 1,
            DiscountPercentage = 0.1m,
            BookingItems = new List<BookingItem>()
        };

        var room2 = new Room
        {
            Id = room2Id,
            Number = "102",
            Price = 150m,
            CapacityAdults = 2,
            CapacityChildren = 1,
            DiscountPercentage = 0.1m,
            BookingItems = new List<BookingItem>()
        };

        mockRoomRepository
            .SetupSequence(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(room1)
            .ReturnsAsync(room2);

        mockRoomRepository
            .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Room, bool>>>()))
            .ReturnsAsync(room1);

        mockBookingRepository
            .Setup(r => r.AddAsync(It.IsAny<Booking>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork
            .Setup(u => u.BeginTransaction(It.IsAny<IsolationLevel>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork
            .Setup(u => u.CommitTransaction())
            .ReturnsAsync(Result.Success());

        // Act
        var result = await bookingService.CreateBooking(cart);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.BookingItems.Count);
        Assert.Equal(90m + 135m, result.Value.TotalPrice); // (100-10) + (150-15)
        
        mockBookingRepository.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Once);
        mockUnitOfWork.Verify(u => u.CommitTransaction(), Times.Once);
        mockRoomRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Exactly(2));
    }
}