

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

public class UserService(UserRepository repository) : IUserService
{
    public async Task<User> RegisterUser(RegisterDto user, Roles roles = Roles.User)
    {
        PasswordHasher<RegisterDto> passwordHasher = new();
        string hashedPassword = passwordHasher.HashPassword(user, user.Password);

        return await repository.AddUser(user.Username, user.Email, hashedPassword, roles);
    }

    public async Task<User?> GetVerifiedUser(LoginDto user)
    {
        User? dbUser = await repository.GetByUsername(user.Username);
        if (dbUser is null) return null;

        PasswordHasher<User> passwordHasher = new();
        var result = passwordHasher.VerifyHashedPassword(dbUser, dbUser.HashedPassword, user.Password);
        if (result != PasswordVerificationResult.Success)
        {
            return null;
        }
        return dbUser;
    }

}