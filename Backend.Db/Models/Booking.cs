namespace Backend.Db.Models;

public class Booking : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    public decimal TotalPrice { get; set; }
    public string ConfirmationNumber { get; set; } = null!;


    public ICollection<BookingItem> BookingItems { get; set; } = null!;
}