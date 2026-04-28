namespace Backend.Db.Models;

public class Review : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int HotelId { get; set; }

    public Hotel Hotel { get; set; } = null!;

    public required int Rating { get; set; }

    public string? Comment { get; set; }
}