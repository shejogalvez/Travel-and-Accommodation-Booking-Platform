using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.ECommerce;
using Backend.Auth.Utils;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Backend.Db.Utils;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Endpoints;

[Route("api/shopping-cart")]
[Authorize]
public class ShoppingCartController(ShoppingCartService cartService) : ControllerBase
{
    [HttpGet]
    [Route("")]
    public async Task<Results<Ok<CartResponseDTO>, NotFound<ErrorDetail>>> GetActiveShoppingCart()
    {
        var userId = User.GetLoggedInUserId();
        var dbCart = await cartService.GetCartByCustomerIdAsync(userId);
        if (dbCart is null)
        {
            return TypedResults.NotFound(new ErrorDetail("There is no cart avaliable for this user"));
        }
        var result = CartToDto(dbCart);
        return TypedResults.Ok(result);
    }
    [HttpPost]
    [Route("")]
    public async Task<IResult> CreateShoppingCart(
        [FromBody] CreateCartDTO dto,
        [FromServices] IValidator<CreateCartDTO> validator)
    {
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return TypedResults.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
        }
        var userId = User.GetLoggedInUserId();
        var dbCart = await cartService.GetCartByCustomerIdAsync(userId);
        if (dbCart is not null)
        {
            return TypedResults.BadRequest(new ErrorDetail("User already has an active cart"));
        }
        dto.CustomerId = userId;
        var newCartResult = await cartService.CreateShoppingCart(dto);
        return ProcessResult(newCartResult);
    }

    [HttpPost]
    [Route("items")]
    public async Task<IResult> AddItemToShoppingCart(
        [FromBody] AddRoomToCartDTO dto,
        [FromServices] IRepository<Room> roomRepository,
        [FromServices] IValidator<AddRoomToCartDTO> validator)
    {
        var userId = User.GetLoggedInUserId();
        if (dto.CustomerId != 0 && dto.CustomerId != userId)
        {
            return TypedResults.Unauthorized();
        }
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return TypedResults.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
        }
        dto.CustomerId = userId;
        var result = await cartService.AddToCartAsync(dto, roomRepository);
        return ProcessResult(result);
    }

    [HttpDelete]
    [Route("items/{Id}")]
    public async Task<IResult> DeleteItemFromShoppingCart(int Id)
    {
        var userId = User.GetLoggedInUserId();
        var dto = new RemoveCartItemDTO
        {
            CustomerId = userId,
            CartItemId = Id
        };
        var result = await cartService.RemoveCartItemAsync(dto);
        return ProcessResult(result);
    }

    [HttpDelete]
    [Route("")]
    public async Task<Results<InternalServerError<string>, Ok>> 
        ClearShoppingCart()
    {
        var userId = User.GetLoggedInUserId();
        var result = await cartService.ClearCartAsync(userId);
        if (result.IsFailure)
        {
            var detail = new ErrorDetail(result.Error.Description);
            TypedResults.InternalServerError(detail.Error);
        }
        return TypedResults.Ok();
    }

    [HttpPost]
    [Route("submit")]
    public async Task<IResult> SubmitShoppingCart(
        [FromServices] IBookingService bookingService)
    {
        var userId = User.GetLoggedInUserId();
        var result = await cartService.CompleteBuying(userId, bookingService);
        
        if (result.IsFailure)
        {
            var detail = new ErrorDetail(result.Error.Description);
            return result.Error switch
            {
                NotFoundError => TypedResults.NotFound(detail),
                ValidationError => TypedResults.Problem(detail.Error),
                ConflictError => TypedResults.Conflict(detail),
                UnauthorizedError => TypedResults.Unauthorized(),
                _ => TypedResults.InternalServerError(detail)
            };
        }
        return TypedResults.Ok(result.Value);
    }

    private static IResult
        ProcessResult(Result<ShoppingCart> result)
    {
        if (result.IsFailure)
        {
            var detail = new ErrorDetail(result.Error.Description);
            return result.Error switch
            {
                NotFoundError => TypedResults.NotFound(detail),
                ValidationError => TypedResults.Problem(detail.Error),
                UnauthorizedError => TypedResults.Unauthorized(),
                _ => TypedResults.InternalServerError(detail)
            };
        }
        return TypedResults.Ok(CartToDto(result.Value));
    }

    private static CartResponseDTO CartToDto(ShoppingCart cart)
    {
        var cartItemsDto = cart.CartItems?.Select(ci => new CartItemResponseDTO
        {
            Id = ci.Id,
            RoomId = ci.RoomId,
            UnitPrice = ci.UnitPrice,
            Discount = ci.Discount,
            TotalPrice = ci.UnitPrice - ci.Discount
        }).ToList() ?? [];

        // Initialize totals for base price, discount, and amount after discount.
        decimal totalBasePrice = 0;
        decimal totalDiscount = 0;
        decimal totalAmount = 0;
        // Iterate through each cart item DTO to accumulate the totals.
        foreach (var item in cartItemsDto)
        {
            totalBasePrice += item.UnitPrice;   // Sum of base prices (without discount)
            totalDiscount += item.Discount;     // Sum of discounts applied per unit
            totalAmount += item.TotalPrice;     // Sum of final prices after discount
        }

        return new CartResponseDTO
        {
            Id = cart.Id,
            CustomerId = cart.UserId,
            CheckInDate = cart.CheckInDate,
            CheckOutDate = cart.CheckOutDate,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            CartItems = cartItemsDto,
            TotalBasePrice = totalBasePrice,
            TotalDiscount = totalDiscount,
            TotalAmount = totalAmount
        };
    }
}