using System.Data.Common;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Test.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Backend.Test.Repositories;

public class RepositoryTest : BaseRepositoryTest<User>
{
    private readonly Repository<User> _sut;
    public RepositoryTest()
    {
        _sut = new Repository<User>(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntityToDatabase()
    {
        // Arrange
        var user = new User()
        {
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act
        await _sut.AddAsync(user);
        await _sut.SaveAsync();

        // Assert
        var retrievedUser = await _sut.GetByIdAsync(user.Id);
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.Username, retrievedUser.Username);
        Assert.Equal(user.Email, retrievedUser.Email);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllEntities()
    {
        // Arrange
        var user1 = new User()
        {
            Username = "user1",
            Email = "user1@example.com",
            HashedPassword = "hashedpassword1"
        };
        var user2 = new User()
        {
            Username = "user2",
            Email = "user2@example.com",
            HashedPassword = "hashedpassword2"
        };

        await _sut.AddAsync(user1);
        await _sut.AddAsync(user2);
        await _sut.SaveAsync();

        // Act
        var allUsers = await _sut.GetAllAsync();

        // Assert
        Assert.NotNull(allUsers);
        Assert.Equal(2, allUsers.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectEntity()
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
        var retrievedUser = await _sut.GetByIdAsync(user.Id);

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.Id, retrievedUser.Id);
        Assert.Equal(user.Username, retrievedUser.Username);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ShouldReturnNull()
    {
        // Act
        var retrievedUser = await _sut.GetByIdAsync(999);

        // Assert
        Assert.Null(retrievedUser);
    }

    [Fact]
    public async Task Update_ShouldModifyEntity()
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

        var userId = user.Id;
        user.Email = "newemail@example.com";

        // Act
        _sut.Update(user);
        await _sut.SaveAsync();

        // Assert
        var retrievedUser = await _sut.GetByIdAsync(userId);
        Assert.NotNull(retrievedUser);
        Assert.Equal("newemail@example.com", retrievedUser.Email);
    }

    [Fact]
    public async Task Delete_ShouldRemoveEntity()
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

        var userId = user.Id;

        // Act
        _sut.Delete(user);
        await _sut.SaveAsync();

        // Assert
        var retrievedUser = await _sut.GetByIdAsync(userId);
        Assert.Null(retrievedUser);
    }

    [Fact]
    public async Task SaveAsync_ShouldPersistChanges()
    {
        // Arrange
        var user = new User()
        {
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword"
        };

        await _sut.AddAsync(user);

        // Act
        await _sut.SaveAsync();
        var userId = user.Id;

        // Create a new repository instance with different context
        var repository2 = new Repository<User>(_mockDbFactory.CreateDbContext());
        var retrievedUser = await repository2.GetByIdAsync(userId);

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.Username, retrievedUser.Username);
    }

    [Fact]
    public async Task MultipleOperations_ShouldMaintainConsistency()
    {
        // Arrange
        var user1 = new User() { Username = "user1", Email = "user1@example.com", HashedPassword = "pass1" };
        var user2 = new User() { Username = "user2", Email = "user2@example.com", HashedPassword = "pass2" };

        // Act
        await _sut.AddAsync(user1);
        await _sut.AddAsync(user2);
        await _sut.SaveAsync();

        var allUsers = await _sut.GetAllAsync();
        Assert.Equal(2, allUsers.Count());

        user1.Email = "updated1@example.com";
        _sut.Update(user1);
        await _sut.SaveAsync();

        var updatedUser = await _sut.GetByIdAsync(user1.Id);
        Assert.Equal("updated1@example.com", updatedUser!.Email);

        _sut.Delete(user2);
        await _sut.SaveAsync();

        // Assert
        var remainingUsers = await _sut.GetAllAsync();
        Assert.Single(remainingUsers);
    }

    [Fact]
    public async Task AddAsync_WithoutSave_ShouldNotPersist()
    {
        // Arrange
        var user = new User()
        {
            Username = "transientuser",
            Email = "transient@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act
        await _sut.AddAsync(user);
        
        // Create new context to check if data persisted
        var newContext = _mockDbFactory.CreateDbContext();
        var repository3 = new Repository<User>(newContext);
        var allUsers = await repository3.GetAllAsync();

        // Assert
        Assert.Empty(allUsers);
    }

    [Fact]
    public async Task Update_ShouldOnlyUpdateSpecifiedFields()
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

        var originalUsername = user.Username;
        user.Email = "newemail@example.com";

        // Act
        _sut.Update(user);
        await _sut.SaveAsync();

        // Assert
        var retrievedUser = await _sut.GetByIdAsync(user.Id);
        Assert.Equal(originalUsername, retrievedUser!.Username);
        Assert.Equal("newemail@example.com", retrievedUser.Email);
    }

    [Fact]
    public async Task GetFilteredAsync_ShouldReturnEntitiesMatchingCombinedFilters()
    {
        // Arrange
        var user1 = new User() { Username = "admin1", Email = "user1@example.com", HashedPassword = "pass1" };
        var user2 = new User() { Username = "adminUser", Email = "admin@example.com", HashedPassword = "pass2" };
        var user3 = new User() { Username = "admin2", Email = "admin2@example.com", HashedPassword = "pass3" };
        var user4 = new User() { Username = "user", Email = "admin3@example.com", HashedPassword = "pass4" };

        await _sut.AddAsync(user1);
        await _sut.AddAsync(user2);
        await _sut.AddAsync(user3);
        await _sut.AddAsync(user4);
        await _sut.SaveAsync();

        // Act
        var filteredUsers = await _sut.GetFilteredAsync(
            user => user.Username.StartsWith("admin"),
            user => user.Email.Contains("admin")
        );

        // Assert
        Assert.NotNull(filteredUsers);
        Assert.Equal(2, filteredUsers.Count());
        Assert.Contains(filteredUsers, user => user.Username == "adminUser");
        Assert.Contains(filteredUsers, user => user.Username == "admin2");
    }

    [Fact]
    public async Task GetFilteredPaginatedAsync_ShouldReturnNextPageUsingLastIdAndFilters()
    {
        // Arrange
        var users = new[]
        {
            new User() { Username = "user1", Email = "user1@example.com", HashedPassword = "pass1" },
            new User() { Username = "user2", Email = "user2@example.com", HashedPassword = "pass2" },
            new User() { Username = "admin", Email = "admin@example.com", HashedPassword = "pass3" },
            new User() { Username = "user3", Email = "user3@example.com", HashedPassword = "pass4" },
            new User() { Username = "user4", Email = "user4@example.com", HashedPassword = "pass5" }
        };

        foreach (var user in users)
        {
            await _sut.AddAsync(user);
        }

        await _sut.SaveAsync();

        // Act
        var firstPage = await _sut.GetFilteredPaginatedAsync(2, 0, user => user.Username.StartsWith("user"));
        var lastIdFromFirstPage = firstPage.Last().Id;
        var secondPage = await _sut.GetFilteredPaginatedAsync(2, lastIdFromFirstPage, user => user.Username.StartsWith("user"));

        // Assert
        Assert.Equal(2, firstPage.Count());
        Assert.All(firstPage, user => Assert.StartsWith("user", user.Username));
        Assert.Equal(2, secondPage.Count());
        Assert.All(secondPage, user => Assert.StartsWith("user", user.Username));
        Assert.True(firstPage.Max(u => u.Id) < secondPage.Min(u => u.Id));
        Assert.DoesNotContain(firstPage, user => user.Username == "admin");
        Assert.DoesNotContain(secondPage, user => user.Username == "admin");
    }

    [Fact]
    public async Task Update_UntrackedEntity_ShouldUpdateIfExists()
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

        var userId = user.Id;

        var newContext = _mockDbFactory.CreateDbContext();
        var newRepo = new Repository<User>(newContext);
        var untrackedUser = new User()
        {
            Id = userId,
            Username = "newUser",
            Email = "newemail@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act
        newRepo.Update(untrackedUser);
        var result = await newRepo.SaveAsync();

        // Assert
        Assert.True(result.IsSuccess);
        var retrievedUser = await newRepo.GetByIdAsync(untrackedUser.Id);
        Assert.NotNull(retrievedUser);
        Assert.Equal("newemail@example.com", retrievedUser.Email);
    }

    [Fact]
    public async Task Update_UntrackedEntity_ShouldFailIfNotExists()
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

        var userId = user.Id;

        var newContext = _mockDbFactory.CreateDbContext();
        var newRepo = new Repository<User>(newContext);
        var untrackedUser = new User()
        {
            Id = 9999,
            Username = "newUser",
            Email = "newemail@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act & Assert
        newRepo.Update(untrackedUser);
        var result = await newRepo.SaveAsync(); 
        
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Update_NewEntity_ShouldCreateNewUser_Whatever()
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

        var newUser = new User()
        {
            Username = "newUser",
            Email = "newemail@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act & Assert
        _sut.Update(newUser);
        await _sut.SaveAsync(); 
        
        var savedUsers = await _sut.GetAllAsync();
        Assert.Equal(2, savedUsers.Count);
    }

    
    [Fact]
    public async Task Delete_UntrackedEntity_ShouldFailIfNotExists()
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

        var userId = user.Id;

        var newContext = _mockDbFactory.CreateDbContext();
        var newRepo = new Repository<User>(newContext);
        var untrackedUser = new User()
        {
            Id = 9999,
            Username = "newUser",
            Email = "newemail@example.com",
            HashedPassword = "hashedpassword"
        };

        // Act & Assert
        newRepo.Delete(untrackedUser);
        var result = await newRepo.SaveAsync(); 
        
        Assert.True(result.IsFailure);
    }
}
