using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Db.Repository;

public interface IUserRepository : IRepository<User>
{
    Task<List<User>> GetByRole(Roles roles);
    Task<User?> GetByUsername(string username);
}

public class UserRepository(
    TravelAndBookingDbContext context,
    IRepositoryRequestValidator<User> validator)
    : Repository<User>(context, validator), IUserRepository
{
    public async Task<User?> GetByUsername(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
    }

    public async Task<List<User>> GetByRole(Roles roles)
    {
        return await _context.Users.Where(x => (x.Roles & roles) == roles).ToListAsync();
    }
}