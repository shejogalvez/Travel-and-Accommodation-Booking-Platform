using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Backend.Db.Repository;
using Backend.Test.Helpers;
using Castle.Core.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Backend.Test.Repositories;

public class UserRepositoryTest : BaseRepositoryTest<User>
{
    private readonly UserRepository _sut;

    public UserRepositoryTest()
    {
        _sut = new UserRepository(_context, _validator);
    }

    [Fact]
    public async Task GetByUsername_ShouldReturnCorrectUser()
    {
        // Arrange
        var user = new User()
        {
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword"
        };

        await _sut.AddAsync(user);
        await _sut.SaveAsync();

        // Act
        var retrievedUser = await _sut.GetByUsername("testuser");

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal("testuser", retrievedUser.Username);
        Assert.Equal("test@example.com", retrievedUser.Email);
    }

    [Fact]
    public async Task GetByUsername_WithNonExistentUsername_ShouldReturnNull()
    {
        // Act
        var retrievedUser = await _sut.GetByUsername("nonexistent");

        // Assert
        Assert.Null(retrievedUser);
    }

    [Fact]
    public async Task GetByUsername_ShouldReturnUserWithExactMatch()
    {
        // Arrange
        var user1 = new User() { Username = "testuser", Email = "user1@example.com", HashedPassword = "pass1" };
        var user2 = new User() { Username = "testuser2", Email = "user2@example.com", HashedPassword = "pass2" };

        await _sut.AddAsync(user1);
        await _sut.AddAsync(user2);
        await _sut.SaveAsync();

        // Act
        var retrievedUser = await _sut.GetByUsername("testuser");

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal("testuser", retrievedUser.Username);
        Assert.NotEqual("testuser2", retrievedUser.Username);
    }

    [Fact]
    public async Task GetByRole_ShouldReturnUsersWithSpecifiedRole()
    {
        // Arrange
        var adminUser = new User()
        {
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.RootAdmin
        };
        var regularUser = new User()
        {
            Username = "user",
            Email = "user@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        await _sut.AddAsync(adminUser);
        await _sut.AddAsync(regularUser);
        await _sut.SaveAsync();

        // Act
        var adminUsers = await _sut.GetByRole(Roles.RootAdmin);

        // Assert
        Assert.NotNull(adminUsers);
        Assert.Single(adminUsers);
        Assert.Equal("admin", adminUsers.First().Username);
    }

    [Fact]
    public async Task GetByRole_ShouldReturnMultipleUsersWithSameRole()
    {
        // Arrange
        var user1 = new User()
        {
            Username = "user1",
            Email = "user1@example.com",
            HashedPassword = "pass1",
            Roles = Roles.User
        };
        var user2 = new User()
        {
            Username = "user2",
            Email = "user2@example.com",
            HashedPassword = "pass2",
            Roles = Roles.User
        };
        var adminUser = new User()
        {
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "pass3",
            Roles = Roles.RootAdmin
        };

        await _sut.AddAsync(user1);
        await _sut.AddAsync(user2);
        await _sut.AddAsync(adminUser);
        await _sut.SaveAsync();

        // Act
        var regularUsers = await _sut.GetByRole(Roles.User);

        // Assert
        Assert.NotNull(regularUsers);
        Assert.Equal(2, regularUsers.Count);
        Assert.All(regularUsers, u => Assert.True((u.Roles & Roles.User) == Roles.User));
    }

    [Fact]
    public async Task GetByRole_WithNoUsersOfRole_ShouldReturnEmptyList()
    {
        // Arrange
        var user = new User()
        {
            Username = "user",
            Email = "user@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        await _sut.AddAsync(user);
        await _sut.SaveAsync();

        // Act
        var adminUsers = await _sut.GetByRole(Roles.RootAdmin);

        // Assert
        Assert.NotNull(adminUsers);
        Assert.Empty(adminUsers);
    }

    [Fact]
    public async Task GetByRole_WithMultipleRoles_ShouldReturnUsersWithAllRoles()
    {
        // Arrange
        var adminUser = new User()
        {
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "pass1",
            Roles = Roles.RootAdmin | Roles.User
        };
        var regularUser = new User()
        {
            Username = "user",
            Email = "user@example.com",
            HashedPassword = "pass2",
            Roles = Roles.User
        };

        await _sut.AddAsync(adminUser);
        await _sut.AddAsync(regularUser);
        await _sut.SaveAsync();

        // Act
        var userRoleUsers = await _sut.GetByRole(Roles.User);

        // Assert
        Assert.NotNull(userRoleUsers);
        Assert.Equal(2, userRoleUsers.Count);
    }

    [Fact]
    public async Task GetByRole_ShouldFilterByExactRoleBitwise()
    {
        // Arrange
        var adminUser = new User()
        {
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "pass1",
            Roles = Roles.RootAdmin
        };
        var adminUser2 = new User()
        {
            Username = "admin2",
            Email = "admin2@example.com",
            HashedPassword = "pass2",
            Roles = Roles.Admin
        };

        await _sut.AddAsync(adminUser);
        await _sut.AddAsync(adminUser2);
        await _sut.SaveAsync();

        // Act
        var adminUsers = await _sut.GetByRole(Roles.RootAdmin);
        var regularAdminUsers = await _sut.GetByRole(Roles.Admin);

        // Assert
        Assert.Single(adminUsers);
        Assert.Single(regularAdminUsers);
        Assert.NotEqual(adminUsers.First().Username, regularAdminUsers.First().Username);
    }

    [Fact]
    public async Task GetByUsername_ShouldBeCaseSensitive()
    {
        // Arrange
        var user = new User()
        {
            Username = "TestUser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword"
        };

        await _sut.AddAsync(user);
        await _sut.SaveAsync();

        // Act
        var resultCorrectCase = await _sut.GetByUsername("TestUser");
        var resultDifferentCase = await _sut.GetByUsername("testuser");

        // Assert
        Assert.NotNull(resultCorrectCase);
        Assert.Null(resultDifferentCase);
    }

    [Fact]
    public async Task GetByRole_ShouldHandleUserWithNoRoles()
    {
        // Arrange
        var userNoRole = new User()
        {
            Username = "noroleuser",
            Email = "norole@example.com",
            HashedPassword = "pass1",
            Roles = 0  // No roles
        };

        await _sut.AddAsync(userNoRole);
        await _sut.SaveAsync();

        // Act
        var usersWithUserRole = await _sut.GetByRole(Roles.User);

        // Assert
        Assert.NotNull(usersWithUserRole);
        Assert.Empty(usersWithUserRole);
    }

    [Fact]
    public async Task DbContext_ShouldNotAllowSameUsername()
    {
        // Arrange
        var user1 = new User() { Username = "user", Email = "user1@example.com", HashedPassword = "pass1" };
        var user2 = new User() { Username = "user", Email = "user2@example.com", HashedPassword = "pass2" };

        // Act
        var result1 = await _sut.AddAsync(user1);
        var result2 = await _sut.AddAsync(user2);

        // Assert
        var saveResult = await _sut.SaveAsync();
        Assert.True(result1.IsSuccess);
        // TODO: AddAsync should catch error instead of being catched on SaveAsync
        Assert.True(result2.IsFailure || saveResult.IsFailure);
    }

    [Fact]
    public async Task DbContext_ShouldNotAllowSameEmail()
    {
        // Arrange
        var user1 = new User() { Username = "user1", Email = "user@example.com", HashedPassword = "pass1" };
        var user2 = new User() { Username = "user2", Email = "user@example.com", HashedPassword = "pass2" };

        // Act
        var result1 = await _sut.AddAsync(user1);
        var result2 = await _sut.AddAsync(user2);

        // Assert
        var saveResult = await _sut.SaveAsync();
        Assert.True(result1.IsSuccess);
        // TODO: AddAsync should catch error instead of being catched on SaveAsync
        Assert.True(result2.IsFailure || saveResult.IsFailure);
    }
}
