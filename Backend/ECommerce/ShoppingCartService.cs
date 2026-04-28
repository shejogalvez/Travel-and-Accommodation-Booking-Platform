using Microsoft.EntityFrameworkCore;
using Backend.Db.Models;
using Backend.Dto;
using Backend.Db.Repository;
using Backend.Db.Utils;

namespace Backend.ECommerce;

public class ShoppingCartService(IRepository<ShoppingCart> repository)
{
    // Dependency injection of the ApplicationDbContext to interact with the database.
    private readonly IRepository<ShoppingCart> _repository = repository;

    public async Task<ShoppingCart?> GetCartByCustomerIdAsync(int customerId)
    {
        var cart = await _repository.GetCustomerActiveCart(customerId);
        return cart;
    }


    public async Task<Result<ShoppingCart>> CreateShoppingCart(CreateCartDTO dto)
    {
        var cart = new ShoppingCart
        {
            UserId = dto.CustomerId,
            IsCheckedOut = false,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
        };
        await _repository.AddAsync(cart);
        return (await _repository.SaveAsync())
            .ToResult(cart);
}

    public async Task<Result<ShoppingCart>> AddToCartAsync(AddRoomToCartDTO dto, IRepository<Room> roomRepository)
    {
        Room? product = await roomRepository.GetByIdAsync(dto.RoomId);
        if (product is null)
        {
            return Error.NotFound($"Room with id {dto.RoomId} not found");
        }
        ShoppingCart? cart = await GetCartByCustomerIdAsync(dto.CustomerId);
        if (cart is null)
        {
            return Error.NotFound("Active cart not found.");
        }
        if (cart.CartItems.FirstOrDefault(x => x.RoomId == product.Id) is not null)
        {
            return Error.BadRequest($"Room with id {dto.RoomId} is already in cart");
        }
        var discount = product.Price * product.DiscountPercentage;
        var cartItem = cart.CartItems.FirstOrDefault(x => x.RoomId == dto.RoomId);
        if (cartItem is null)
        {
            cartItem = new CartItem
            {
                RoomId = dto.RoomId,
                UnitPrice = product.Price,
                Discount = discount,
            };
            cart.CartItems.Add(cartItem);
        }
        cart.UpdatedAt = DateTime.UtcNow;
        _repository.Update(cart);
        Result saveResult = await _repository.SaveAsync();
        return cart;
    }

    public async Task<Result> ClearCartAsync(int customerId)
    {
        var cart = await GetCartByCustomerIdAsync(customerId);
        if (cart is not null)
        {
            _repository.Delete(cart);
            await _repository.SaveAsync();
        }
        return Result.Success();
    }

    public async Task<Result<ShoppingCart>> RemoveCartItemAsync(RemoveCartItemDTO dto)
    {
        ShoppingCart? cart = await GetCartByCustomerIdAsync(dto.CustomerId);
        if (cart is null)
        {
            return Error.NotFound("Active cart not found.");
        }
        CartItem? cartItem = cart.CartItems.FirstOrDefault(x => x.CartId == dto.CartItemId);
        if (cartItem is null)
        {
            return Error.NotFound("Cart item to delete was not found.");
        }
        cart.CartItems.Remove(cartItem);
        cart.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveAsync();

        return cart;
    }

    public async Task<Result<Booking>> CompleteBuying(
        int userId,
        IBookingService bookingService) // shouldn't be passed here
    {
        var activeCart = await GetCartByCustomerIdAsync(userId);
        if (activeCart is null)
        {
            return Error.NotFound("Cart not found");
        }
        if (activeCart.UserId != userId)
        {
            return Error.Unauthorized("");
        }
        // TODO: Complete payment
        // this is a placeholder
        var result = await bookingService.CreateBooking(activeCart);
        if (result.IsFailure)
        {
            return result;
        }
        activeCart.IsCheckedOut = true;
        _repository.Update(activeCart);
        return (await _repository.SaveAsync()).ToResult(result.Value);
        
    }
}