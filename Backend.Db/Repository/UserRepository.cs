using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Db.Repository;

public static class RepositoryUserExtensions
{
    public static async Task<User?> GetByUsernameOrEmail(this IRepository<User> repository, string input)
    {
        return await repository.FirstOrDefaultAsync(x => x.Username == input || x.Email == input);
    }

    public static async Task<List<User>> GetByRole(this IRepository<User> repository, Roles roles)
    {
        return await repository.GetAsync(filter: x => (x.Roles & roles) == roles);
    }
}