using Backend.Auth;
using Backend.Db.Repository;
using Backend.Db.Models;
using Backend.Dto;
using Moq;
using Microsoft.AspNetCore.Identity;
using Backend.Db.Utils;
using System.Linq.Expressions;

namespace Backend.Test.Services;
public class UserTest
{
    private readonly UserService sut;
    private readonly Mock<IRepository<User>> mockRepository = new ();
    private readonly Mock<IPasswordHasher<User>> mockPasswordHasher = new ();
    public UserTest()
    {
        var repo = mockRepository.Object;
        var hasher = mockPasswordHasher.Object;
        sut = new (repo, hasher);
    }

    [Fact]
    public async Task RegisterUser_ShouldCallDependenciesAndReturnUser()
    {
        string hashedPassword = "hashedPasswordTest";
        RegisterDto input = new () { Email="email", Username="username", Password="password" };
        mockRepository.Setup(x => x.AddAsync(It.Is<User>(
            x => x.Email==input.Email && x.Username==input.Username && x.HashedPassword==hashedPassword)))
            .Returns(async () => Result.Success())
            .Verifiable();
        mockPasswordHasher.Setup(x => x.HashPassword(It.IsAny<User>(), It.IsAny<string>()))
            .Returns(hashedPassword)
            .Verifiable();

        var result = await sut.RegisterUser(input);

        mockRepository.Verify();
        mockPasswordHasher.Verify();
        Assert.Equal(input.Username, result.Username);
    }

    [Fact]
    public async Task UserVerifying_ShouldReturnUserOnSuccess()
    {
        LoginDto input = new () { Username="username", Password="password" };
        User testUser = new () { Username="username", HashedPassword="hashed"};
        mockRepository.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(testUser)
            .Verifiable();
        mockPasswordHasher.Setup(x => x.VerifyHashedPassword(testUser, testUser.HashedPassword, input.Password))
            .Returns(PasswordVerificationResult.Success)
            .Verifiable();

        var result = await sut.GetVerifiedUser(input);

        mockRepository.Verify();
        mockPasswordHasher.Verify();
        Assert.Equal(testUser, result);
    }

    [Fact]
    public async Task GetVerifiedUser_ShouldReturnNullOnUserNotFound()
    {
        LoginDto input = new () { Username="username", Password="password" };
        mockRepository.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(async () => null)
            .Verifiable();

        var result = await sut.GetVerifiedUser(input);

        mockRepository.Verify();
        mockPasswordHasher.Verify(x => x.VerifyHashedPassword(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        Assert.Null(result);
    }


    [Fact]
    public async Task GetVerifiedUser_ShouldReturnNullOnPasswordNotMatching()
    {
        LoginDto input = new () { Username="username", Password="password" };
        User testUser = new () { Username="username", HashedPassword="hashed"};
        mockRepository.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(testUser)
            .Verifiable();
        mockPasswordHasher.Setup(x => x.VerifyHashedPassword(testUser, testUser.HashedPassword, input.Password))
            .Returns(PasswordVerificationResult.Failed)
            .Verifiable();

        var result = await sut.GetVerifiedUser(input);

        mockRepository.Verify();
        mockPasswordHasher.Verify();
        Assert.Null(result);
    }
}