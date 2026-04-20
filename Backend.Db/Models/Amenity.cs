namespace Backend.Db.Models;

public class Amenity : BaseEntity
{
    public required string Name { get; set; }

    public ICollection<Hotel> Hotels { get; set; } = null!;

}