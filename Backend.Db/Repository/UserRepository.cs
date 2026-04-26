using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Db.Repository;

public static class RepositoryUserExtensions
{
    public static async Task<User?> GetByUsername(this IRepository<User> repository, string username)
    {
        return await repository.FirstOrDefaultAsync(x => x.Username == username);
    }

    public static async Task<List<User>> GetByRole(this IRepository<User> repository, Roles roles)
    {
        return await repository.GetAsync(filter: x => (x.Roles & roles) == roles);
    }
}