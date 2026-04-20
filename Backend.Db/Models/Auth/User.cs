using Backend.Db.Models.Auth;

namespace Backend.Db.Models;
public class User : BaseEntity
{
    public string Username { get; set; } = null!;
    
    public string Email { get; set; } = null!;
    
    public string HashedPassword { get; set; } = null!;

    public Roles Roles { get; set; } = Roles.User;

    public ICollection<Booking> Bookings { get; set; } = null!;
    public ICollection<Review> Reviews { get; set; } = null!;
}