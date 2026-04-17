namespace Backend.Db.Models;

public class Amenity : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Hotel> Hotels { get; set; } = null!;

}