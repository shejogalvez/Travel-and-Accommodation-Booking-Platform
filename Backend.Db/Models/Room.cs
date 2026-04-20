using System.ComponentModel.DataAnnotations;

namespace Backend.Db.Models;

public class Room : BaseEntity
{
    public int HotelId { get; set; }

    public Hotel Hotel { get; set; } = null!;

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public required int CapacityAdults { get; set; }

    public required int CapacityChildren { get; set; }

    public bool IsAvailable { get; set; }

    [Range(0, 1)]// Says percentage but values range from 0 to 1;
    public decimal DiscountPercentage { get; set; }

    public ICollection<BookingItem> BookingItems { get; set; } = null!;

    public ICollection<Image<Room>> Images { get; set; } = null!;

    public decimal DiscountedPrice 
    {
        get => Price - (Price * DiscountPercentage);
        private set { }
    }
}