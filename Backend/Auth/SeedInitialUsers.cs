using Backend.Db.Repository;
using Backend.Db.Models.Auth;
using Microsoft.Extensions.Options;
using Backend.Db.Models;
using Backend.Dto;

namespace Backend.Auth;

public class InitialUserOptions
{
    public required string RootAdminUsername { get; set; } 
    public required string RootAdminEmail { get; set; } 
    public required string RootAdminPassword { get; set; } 
}

public class SeedInitialUserService(
    IOptions<InitialUserOptions> options,
    IRepository<User> repository,
    IUserService userService,
    ILogger<SeedInitialUserService> logger
)
{
    private InitialUserOptions _options = options.Value;

    public async Task CreateInitialAdmin()
    {
        // Adds only if superuser don't exist already
        var adminUsers = await repository.GetByRole(Roles.RootAdmin);
        if (adminUsers.Count > 0)
        {
            return;
        }
        var adminData = new RegisterDto()
        {
            Username = _options.RootAdminUsername,
            Email = _options.RootAdminEmail,
            Password = _options.RootAdminPassword,
        };
        await userService.RegisterUser(
            user: adminData,
            roles: Roles.RootAdmin
        );
        logger.LogInformation("RootAdmin was created");
    }
}

public static class SeedInitialUserHelper
{
    public static async void SeedInitialUsers(this IHost app)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var sp = scope.ServiceProvider;
            var seedService = sp.GetService<SeedInitialUserService>();
            if (seedService is not null)
            {
                await seedService.CreateInitialAdmin();
            }
        }
        catch(Exception ex)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding User data.");

        }
        
    }
}