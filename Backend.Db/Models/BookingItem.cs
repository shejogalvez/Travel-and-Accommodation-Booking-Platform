namespace Backend.Db.Models;

public class BookingItem : BaseEntity
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public decimal PricePerNight { get; set; }
}