using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Test.Helpers;

namespace Backend.Test.Repositories;

public class RepositoryTest
{
    private readonly MockDb _mockDbFactory = new();
    private readonly TravelAndBookingDbContext _context;
    private readonly Repository<User> _sut;

    public RepositoryTest()
    {
        _context = _mockDbFactory.CreateDbContext();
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
        var retrievedUser = await _sut.GetByIdAsync(user.UserId);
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
        var retrievedUser = await _sut.GetByIdAsync(user.UserId);

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.UserId, retrievedUser.UserId);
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

        var userId = user.UserId;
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

        var userId = user.UserId;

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
        var userId = user.UserId;

        // Create a new repository instance with the same context
        var repository2 = new Repository<User>(_context);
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

        var updatedUser = await _sut.GetByIdAsync(user1.UserId);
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
        // Don't call SaveAsync
        var repository2 = new Repository<User>(_context);
        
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
        var retrievedUser = await _sut.GetByIdAsync(user.UserId);
        Assert.Equal(originalUsername, retrievedUser!.Username);
        Assert.Equal("newemail@example.com", retrievedUser.Email);
    }
}
