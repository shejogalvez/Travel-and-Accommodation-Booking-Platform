using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.ECommerce;
using Backend.Test.Repositories;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Backend.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Backend.Test.Helpers;
using System.ComponentModel.Design;
using Microsoft.EntityFrameworkCore;
using Backend.Db;
using Backend.Db.Utils;

namespace Backend.Test.Endpoints;

public sealed class ShoppingCartEndpointsTest : BaseRepositoryTest<ShoppingCart>
{
    private readonly IRepository<ShoppingCart> _shoppingCartRepository;
    private readonly IRepository<Room> _roomRepository;
    private readonly IValidator<AddRoomToCartDTO> dtoValidator = MockValidation.GetPassingValidator<AddRoomToCartDTO>();
    private readonly IValidator<CreateCartDTO> dtoCartValidator = MockValidation.GetPassingValidator<CreateCartDTO>();
    private readonly IValidator<RemoveCartItemDTO> dtoRemoveValidator = MockValidation.GetPassingValidator<RemoveCartItemDTO>();
    private ShoppingCartService _cartService;

    public ShoppingCartEndpointsTest()
    {
        _shoppingCartRepository = new Repository<ShoppingCart>(_context);
        _roomRepository = new Repository<Room>(_context);
        _cartService = new ShoppingCartService(_shoppingCartRepository);
        SeedData();
    }

    private void SeedData()
    {
        SeedDatabaseAsync(_context).GetAwaiter().GetResult();
    }

    private static async Task SeedDatabaseAsync(TravelAndBookingDbContext context)
    {
        // Create test users
        var user1 = new User { Username = "testuser1", Email = "test1@example.com", HashedPassword = "hash" };
        var user2 = new User { Username = "testuser2", Email = "test2@example.com", HashedPassword = "hash" };
        context.Users.AddRange(user1, user2);
        await context.SaveChangesAsync();

        // Create cities
        var newYork = new City { Name = "New York", Country = "USA", PostOffice = "10001" };
        var paris = new City { Name = "Paris", Country = "France", PostOffice = "75001" };
        context.Cities.AddRange(newYork, paris);
        await context.SaveChangesAsync();

        // Create hotels
        var hotel1 = new Hotel { Name = "Grand Hotel NY", City = newYork, StarRating = 5, ThumbnailImage = "image1.jpg" };
        var hotel2 = new Hotel { Name = "Luxury Paris", City = paris, StarRating = 4, ThumbnailImage = "image2.jpg" };
        context.Hotels.AddRange(hotel1, hotel2);
        await context.SaveChangesAsync();

        // Create rooms
        var room1 = new Room { Hotel = hotel1, CapacityAdults = 2, CapacityChildren = 0, Price = 100, DiscountPercentage = 0.1m, Number = "101" };
        var room2 = new Room { Hotel = hotel1, CapacityAdults = 4, CapacityChildren = 2, Price = 200, DiscountPercentage = 0.2m, Number = "102" };
        var room3 = new Room { Hotel = hotel2, CapacityAdults = 2, CapacityChildren = 1, Price = 150, DiscountPercentage = 0.15m, Number = "201" };
        context.Rooms.AddRange(room1, room2, room3);
        await context.SaveChangesAsync();

        // Create shopping carts
        var cart1 = new ShoppingCart { User = user1, IsCheckedOut = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CheckInDate = DateTime.UtcNow, CheckOutDate = DateTime.UtcNow.AddDays(1) };
        var cart2 = new ShoppingCart { User = user2, IsCheckedOut = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CheckInDate = DateTime.UtcNow, CheckOutDate = DateTime.UtcNow.AddDays(2) };
        context.ShoppingCarts.AddRange(cart1, cart2);
        await context.SaveChangesAsync();

        // Add cart items to cart1
        var cartItem1 = new CartItem { Cart = cart1, Room = room1, UnitPrice = room1.Price, Discount = room1.Price * room1.DiscountPercentage };
        var cartItem2 = new CartItem { Cart = cart1, Room = room2, UnitPrice = room2.Price, Discount = room2.Price * room2.DiscountPercentage };
        context.CartItems.AddRange(cartItem1, cartItem2);

        // Add bookings to hotel1
        var booking1 = new Booking { User = user2, CheckIn = DateTime.UtcNow.AddDays(-1), CheckOut = DateTime.UtcNow.AddDays(2), ConfirmationNumber="0" };
        var booking2 = new Booking { User = user2, CheckIn = DateTime.UtcNow.AddDays(5), CheckOut = DateTime.UtcNow.AddDays(7), ConfirmationNumber="1" };
        context.Bookings.AddRange(booking1, booking2);
        context.BookingItems.AddRange(
            new BookingItem { Booking = booking1, Room = room1 },
            new BookingItem { Booking = booking2, Room = room2 }
        );
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
    }

    private ShoppingCartController CreateControllerWithUser(int userId)
    {
        var controller = new ShoppingCartController(_cartService);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
        controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };
        return controller;
    }

    [Fact]
    public async Task GetActiveShoppingCart_WithValidUser_ReturnsCart()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);

        // Act
        var response = await controller.GetActiveShoppingCart();

        // Assert
        var okResult = Assert.IsType<Ok<CartResponseDTO>>(response.Result);
        Assert.NotNull(okResult);
        Assert.NotNull(okResult.Value);
        Assert.Equal(userId, okResult.Value.CustomerId);
        Assert.Equal(2, okResult.Value.CartItems?.Count);
    }

    [Fact]
    public async Task GetActiveShoppingCart_WithUserWithoutCart_ReturnsNotFound()
    {
        // Arrange
        var userId = 999; // Non-existent user
        var controller = CreateControllerWithUser(userId);

        // Act
        var response = await controller.GetActiveShoppingCart();

        // Assert
        var notFoundResult = Assert.IsType<NotFound<ErrorDetail>>(response.Result);
        Assert.NotNull(notFoundResult);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task AddItemToShoppingCart_WithValidData_AddsItemToCart()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var dto = new AddRoomToCartDTO { CustomerId = userId, RoomId = 3, };

        // Act
        var response = await controller.AddItemToShoppingCart(dto, _roomRepository, dtoValidator);

        // Assert
        var okResult = Assert.IsType<Ok<CartResponseDTO>>(response);
        Assert.NotNull(okResult);
        Assert.NotNull(okResult.Value);
        Assert.True(okResult.Value.CartItems?.Count >= 2);
    }

    [Fact]
    public async Task AddItemToShoppingCart_WithMismatchedUserId_ReturnsUnauthorized()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var dto = new AddRoomToCartDTO { CustomerId = 999, RoomId = 1, };

        // Act
        var response = await controller.AddItemToShoppingCart(dto, _roomRepository, dtoValidator);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedHttpResult>(response);
        Assert.NotNull(unauthorizedResult);
    }

    [Fact]
    public async Task AddItemToShoppingCart_WithInvalidRoom_ReturnsNotFound()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var dto = new AddRoomToCartDTO { CustomerId = userId, RoomId = 999, }; // Non-existent room

        // Act
        var response = await controller.AddItemToShoppingCart(dto, _roomRepository, dtoValidator);

        // Assert
        var badRequestResult = Assert.IsType<NotFound<ErrorDetail>>(response);
        Assert.NotNull(badRequestResult);
    }

    [Fact]
    public async Task CreateShoppingCart_WithValExistingUser_ReturnBadRequest()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var cart = await _shoppingCartRepository.GetCustomerActiveCart(userId);
        Assert.NotNull(cart?.CartItems);
        var cartItemId = cart.CartItems.First().Id;
        var checkIn = DateTime.UtcNow;
        var checkOut = DateTime.UtcNow.AddDays(2);
        var dto = new CreateCartDTO { CustomerId = userId, CheckInDate = checkIn, CheckOutDate = checkOut };

        // Act
        var response = await controller.CreateShoppingCart(dto, dtoCartValidator);

        // Assert
        var okResult = Assert.IsType<BadRequest<ErrorDetail>>(response);
        Assert.NotNull(okResult);
        Assert.NotNull(okResult.Value);
        Assert.Contains("already has an active cart", okResult.Value.Error);
    }

    // [Fact]
    // public async Task UpdateItemInShoppingCart_WithMismatchedUserId_ReturnsUnauthorized()
    // {
    //     // Arrange
    //     var userId = 1;
    //     var controller = CreateControllerWithUser(userId);
    //     var dto = new UpdateCartItemDTO { CustomerId = 999, CartItemId = 1, };

    //     // Act
    //     var response = await controller.UpdateItemInShoppingCart(userId, dto);

    //     // Assert
    //     var unauthorizedResult = Assert.IsType<UnauthorizedHttpResult>(response.Result);
    //     Assert.NotNull(unauthorizedResult);
    // }

    [Fact]
    public async Task ClearShoppingCart_WithValidUser_ClearsAllItems()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var cartId = _context.ShoppingCarts.FirstOrDefault(x => x.UserId == userId)!.Id;

        // Act
        var response = await controller.ClearShoppingCart();

        // Assert
        var okResult = Assert.IsType<Ok>(response.Result);
        Assert.NotNull(okResult);
        

        // Verify cart is empty
        var cart = await _shoppingCartRepository.GetCustomerActiveCart(userId);
        Assert.Null(cart);
        var cartItems = await _context.CartItems.Where(ci => ci.CartId == cartId).ToListAsync();
        Assert.Empty(cartItems);
    }

    [Fact]
    public async Task DeleteItemFromShoppingCart_WithValidData_RemovesItem()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var cart = await _shoppingCartRepository.GetCustomerActiveCart(userId);
        Assert.NotNull(cart?.CartItems);
        var cartItemId = cart.CartItems.First().Id;
        var initialCount = cart.CartItems.Count;
        var dto = new RemoveCartItemDTO { CustomerId = userId, CartItemId = cartItemId };

        // Act
        var response = await controller.DeleteItemFromShoppingCart(dto.CartItemId);

        // Assert
        var okResult = Assert.IsType<Ok<CartResponseDTO>>(response);
        Assert.NotNull(okResult);
        Assert.NotNull(okResult.Value);
        Assert.Equal(initialCount - 1, okResult.Value.CartItems?.Count);
    }

    [Fact]
    public async Task DeleteItemFromShoppingCart_WithInvalidCartItem_ReturnsNotFound()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var cartId = 999;

        // Act
        var response = await controller.DeleteItemFromShoppingCart(cartId);

        // Assert
        var okResult = Assert.IsType<NotFound<ErrorDetail>>(response);
        Assert.NotNull(okResult);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithValidCart_ReturnsOkWithBooking()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();
        var expectedBooking = new Booking { ConfirmationNumber = Guid.NewGuid().ToString(), UserId = userId };
        
        mockBookingService
            .Setup(s => s.CreateBooking(It.IsAny<ShoppingCart>()))
            .ReturnsAsync(Result<Booking>.Success(expectedBooking));

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var okResult = Assert.IsType<Ok<Booking>>(response);
        Assert.NotNull(okResult);
        Assert.NotNull(okResult.Value);
        Assert.Equal(expectedBooking.ConfirmationNumber, okResult.Value.ConfirmationNumber);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithCartNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = 999; // Non-existent user with no cart
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var notFoundResult = Assert.IsType<NotFound<ErrorDetail>>(response);
        Assert.NotNull(notFoundResult);
        Assert.NotNull(notFoundResult.Value);
        Assert.Contains("Cart not found", notFoundResult.Value.Error);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithRoomNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();
        
        // Simulate a NotFound error from booking service (room not found)
        mockBookingService
            .Setup(s => s.CreateBooking(It.IsAny<ShoppingCart>()))
            .ReturnsAsync(Result<Booking>.Failure(Error.NotFound("Room not found")));

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var notFoundResult = Assert.IsType<NotFound<ErrorDetail>>(response);
        Assert.NotNull(notFoundResult);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithRoomAlreadyBooked_ReturnsConflict()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();
        
        // Simulate a Conflict error from booking service (room already booked)
        mockBookingService
            .Setup(s => s.CreateBooking(It.IsAny<ShoppingCart>()))
            .ReturnsAsync(Result<Booking>.Failure(Error.Conflict("This room is already booked in the selected time period")));

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var conflictResult = Assert.IsType<Conflict<ErrorDetail>>(response);
        Assert.NotNull(conflictResult);
        Assert.NotNull(conflictResult.Value);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithUnauthorizedUser_ReturnsUnauthorized()
    {
        // Arrange - This would only happen internally in CompleteBuying
        // if the cart's userId doesn't match the actual userId
        // For this test, we simulate by having a user with a cart but different ID
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();
        
        // Simulate an Unauthorized error
        mockBookingService
            .Setup(s => s.CreateBooking(It.IsAny<ShoppingCart>()))
            .ReturnsAsync(Result<Booking>.Failure(Error.Unauthorized("User not authorized for this action")));

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedHttpResult>(response);
        Assert.NotNull(unauthorizedResult);
    }

    [Fact]
    public async Task SubmitShoppingCart_WithGenericError_ReturnsInternalServerError()
    {
        // Arrange
        var userId = 1;
        var controller = CreateControllerWithUser(userId);
        var mockBookingService = new Mock<IBookingService>();
        
        // Simulate a generic/unexpected error (not specifically NotFound, Conflict, Unauthorized, or ValidationError)
        mockBookingService
            .Setup(s => s.CreateBooking(It.IsAny<ShoppingCart>()))
            .ReturnsAsync(Error.Failure(500, "Unexpected error occurred"));

        // Act
        var response = await controller.SubmitShoppingCart(mockBookingService.Object);

        // Assert
        var internalServerErrorResult = Assert.IsType<InternalServerError<ErrorDetail>>(response);
        Assert.NotNull(internalServerErrorResult);
    }
}