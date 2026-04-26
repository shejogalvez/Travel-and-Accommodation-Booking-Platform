using System.Linq.Expressions;
using Backend.Auth;
using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Backend.Db.Repository;
using Backend.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Backend.Test.Services;

public class SeedInitialUsersTest
{
    private readonly Mock<IOptions<InitialUserOptions>> _mockOptions = new();
    private readonly Mock<IRepository<User>> _mockRepository = new();
    private readonly Mock<IUserService> _mockUserService = new();
    private readonly Mock<ILogger<SeedInitialUserService>> _mockLogger = new();
    private readonly SeedInitialUserService _sut;

    public SeedInitialUsersTest()
    {
        var options = new InitialUserOptions
        {
            RootAdminUsername = "admin",
            RootAdminEmail = "admin@example.com",
            RootAdminPassword = "AdminPassword123!"
        };

        _mockOptions.Setup(x => x.Value).Returns(options);
        _sut = new SeedInitialUserService(
            _mockOptions.Object,
            _mockRepository.Object,
            _mockUserService.Object,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task CreateInitialAdmin_WhenNoAdminExists_ShouldCreateAdmin()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        _mockUserService.Setup(x => x.RegisterUser(
            It.Is<RegisterDto>(dto =>
                dto.Username == "admin" &&
                dto.Email == "admin@example.com" &&
                dto.Password == "AdminPassword123!"),
            Roles.RootAdmin))
            .Returns(Task.FromResult(new User()))
            .Verifiable();

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        _mockUserService.Verify();
    }

    [Fact]
    public async Task CreateInitialAdmin_WhenAdminAlreadyExists_ShouldNotCreateAdmin()
    {
        // Arrange
        var existingAdmin = new User()
        {
            Id = 1,
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.RootAdmin
        };

        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { existingAdmin });

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        _mockUserService.Verify(
            x => x.RegisterUser(It.IsAny<RegisterDto>(), It.IsAny<Roles>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateInitialAdmin_WhenMultipleAdminsExist_ShouldNotCreateAdmin()
    {
        // Arrange
        var admins = new List<User>
        {
            new User()
            {
                Id = 1,
                Username = "admin1",
                Email = "admin1@example.com",
                HashedPassword = "hashedpassword1",
                Roles = Roles.RootAdmin
            },
            new User()
            {
                Id = 2,
                Username = "admin2",
                Email = "admin2@example.com",
                HashedPassword = "hashedpassword2",
                Roles = Roles.RootAdmin
            }
        };

        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(admins);

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        _mockUserService.Verify(
            x => x.RegisterUser(It.IsAny<RegisterDto>(), It.IsAny<Roles>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateInitialAdmin_ShouldUseCorrectRole()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        _mockUserService.Setup(x => x.RegisterUser(
            It.IsAny<RegisterDto>(),
            Roles.RootAdmin))
            .Returns(Task.FromResult(new User()))
            .Verifiable();

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        _mockUserService.Verify(
            x => x.RegisterUser(It.IsAny<RegisterDto>(), Roles.RootAdmin),
            Times.Once);
    }

    [Fact]
    public async Task CreateInitialAdmin_WhenRepositoryThrows_ShouldPropagateException()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _sut.CreateInitialAdmin());
    }

    [Fact]
    public async Task CreateInitialAdmin_ShouldPassCorrectCredentialsToRegisterUser()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        var capturedDto = new RegisterDto();
        _mockUserService.Setup(x => x.RegisterUser(It.IsAny<RegisterDto>(), It.IsAny<Roles>()))
            .Callback<RegisterDto, Roles>((dto, role) => 
            {
                capturedDto = dto;
            })
            .Returns(Task.FromResult(new User()));

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        Assert.Equal("admin", capturedDto.Username);
        Assert.Equal("admin@example.com", capturedDto.Email);
        Assert.Equal("AdminPassword123!", capturedDto.Password);
    }

    [Fact]
    public async Task CreateInitialAdmin_ShouldOnlyCheckForRootAdminRole()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User>())
            .Verifiable();

        _mockUserService.Setup(x => x.RegisterUser(It.IsAny<RegisterDto>(), It.IsAny<Roles>()))
            .Returns(Task.FromResult(new User()));

        // Act
        await _sut.CreateInitialAdmin();

        // Assert
        _mockRepository.Verify();
    }
}
