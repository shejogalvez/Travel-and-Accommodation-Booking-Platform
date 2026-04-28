using System.ComponentModel.DataAnnotations;

namespace Backend.Dto;

public record class CreateCartDTO
{
    public int CustomerId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
}

// DTO for adding an item to the cart
public record class AddRoomToCartDTO
{
    public int CustomerId { get; set; }
    public int RoomId { get; set; }
}


// DTO for removing an item from the cart
public class RemoveCartItemDTO
{
    public int CustomerId { get; set; }

    public int CartItemId { get; set; }
}




// DTO for returning cart item details
public class CartItemResponseDTO
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string? ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
}

// DTO for returning cart details
public class CartResponseDTO
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public decimal TotalBasePrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<CartItemResponseDTO> CartItems { get; set; } = null!;
}