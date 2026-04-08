using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Repository;

public class UserRepository(TravelAndBookingDbContext context)
{
    public async Task<User> AddUser(string username, string email, string hashedPassword, Roles roles = Roles.User)
    {
        var user = new User()
        {
            Username = username,
            Email = email,
            HashedPassword = hashedPassword,
            Roles = roles,
        };
        context.Add(user);
        await context.SaveChangesAsync();
        return user;
    }
    public async Task<User?> GetByUsername(string username)
    {
        return await context.Users.FirstOrDefaultAsync(x => x.Username == username);
    }

    public async Task<List<User>> GetByRole(Roles roles)
    {
        return await context.Users.Where(x => (x.Roles & roles) == roles).ToListAsync();
    }
}