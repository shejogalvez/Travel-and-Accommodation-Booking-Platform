using Backend.Db.Models.Auth;

namespace Backend.Db.Models;
public class User 
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;
    
    public string Email { get; set; } = null!;
    
    public string HashedPassword { get; set; } = null!;

    public Roles Roles { get; set; } = Roles.User;
}