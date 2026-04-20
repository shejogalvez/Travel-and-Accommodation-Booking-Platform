namespace Backend.Db.Models;

public class ShoppingCart : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsCheckedOut { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public required DateTime CheckInDate { get; set; }
    public required DateTime CheckOutDate { get; set; }

    public ICollection<CartItem> CartItems { get; set; } = null!;

}