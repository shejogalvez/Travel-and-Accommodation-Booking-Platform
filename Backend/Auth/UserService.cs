

using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Microsoft.AspNetCore.Identity;

namespace Backend.Auth;

public class UserService(UserRepository repository)
{
    public async Task<User> RegisterUser(RegisterDto user)
    {
        PasswordHasher<RegisterDto> passwordHasher = new ();
        string hashedPassword = passwordHasher.HashPassword(user, user.Password);

        return await repository.AddUser(user.Username, user.Email, hashedPassword);
    }

    public async Task<User?> VerifyUserCredentials(LoginDto user)
    {
        User? dbUser = await repository.GetByUsername(user.Username);
        if (dbUser is null) return null;

        PasswordHasher<User> passwordHasher = new ();
        var result = passwordHasher.VerifyHashedPassword(dbUser, dbUser.HashedPassword, user.Password);
        if (result != PasswordVerificationResult.Success)
        {
            return null;
        }
        return dbUser;
    }
    
}