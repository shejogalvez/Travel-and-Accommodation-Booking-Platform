namespace Backend.Db.Models;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public ShoppingCart Cart { get; set; } = null!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}