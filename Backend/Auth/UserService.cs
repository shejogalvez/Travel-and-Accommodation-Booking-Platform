

using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Backend.Db.Repository;
using Backend.Dto;
using Microsoft.AspNetCore.Identity;

namespace Backend.Auth;

public interface IUserService
{
    Task<User?> GetVerifiedUser(LoginDto user);
    Task<User> RegisterUser(RegisterDto user, Roles roles = Roles.User);
}

public class UserService(IRepository<User> repository, IPasswordHasher<User> passwordHasher) : IUserService
{
    public async Task<User> RegisterUser(RegisterDto user, Roles roles = Roles.User)
    {
        User dbUser = new () { Email=user.Email, Username=user.Username, Roles=roles };
        string hashedPassword = passwordHasher.HashPassword(dbUser, user.Password);
        dbUser.HashedPassword = hashedPassword;

        await repository.AddAsync(dbUser);
        await repository.SaveAsync();

        return dbUser;
    }

    public async Task<User?> GetVerifiedUser(LoginDto user)
    {
        User? dbUser = await repository.GetByUsernameOrEmail(user.Username);
        if (dbUser is null) return null;

        var result = passwordHasher.VerifyHashedPassword(dbUser, dbUser.HashedPassword, user.Password);
        if (result != PasswordVerificationResult.Success)
        {
            return null;
        }
        return dbUser;
    }

}