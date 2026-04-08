using Backend.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Repository;

public class UserRepository(TravelAndBookingDbContext context)
{
    public async Task<User> AddUser(string username, string email, string hashedPassword)
    {
        var user = new User()
        {
            Username = username,
            Email = email,
            HashedPassword = hashedPassword
        };
        context.Add(user);
        await context.SaveChangesAsync();
        return user;
    }
    public async Task<User?> GetByUsername(string username)
    {
        return await context.Users.FirstOrDefaultAsync(x => x.Username == username);
    }
}