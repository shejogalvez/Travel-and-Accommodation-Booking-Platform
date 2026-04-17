using Backend.Db.Models;

namespace Backend.Db.Projections;

public class HotelWithDiscountedRoom
{
    public Hotel Hotel { get; set; } = null!;

    public Room DiscountedRoom { get; set; } = null!;
}