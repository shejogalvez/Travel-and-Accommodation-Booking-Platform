using Backend.Endpoints;
using Moq;
using Backend.Auth;
using Backend.Dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Backend.Db.Models;
using FluentValidation;
using Xunit.Sdk;
using FluentValidation.Results;
using Backend.Test.Helpers;

namespace Backend.Test.Endpoints;

public class AuthTest
{

    private Mock<IUserService> _mockUserService = new ();
    private Mock<IJwtTokenGenerator> _mockTokenGenerator = new ();
    private readonly AuthEndpoints controller = new ();

    [Fact]
    public async Task LoginSuccessTest()
    {
        // Arrange
        _mockUserService.Setup(x => x.GetVerifiedUser(It.IsAny<LoginDto>()))
            .Returns(async () => new User());
        _mockTokenGenerator.Setup(x => x.GenerateToken(It.IsAny<User>()))
            .Returns("token");
        LoginDto loginInput = new () { Username = "test", Password = "test" };

        // Act
        var result = await controller.LoginUser(_mockTokenGenerator.Object, _mockUserService.Object, loginInput);

        // Assert
        Assert.IsType<Results<Ok<JwtTokenResponse>, UnauthorizedHttpResult>>(result);

        var jwtResult = (Ok<JwtTokenResponse>) result.Result;

        Assert.NotNull(jwtResult);
    }

    [Fact]
    public async Task LoginFailTest()
    {
        // Arrange
        var service = _mockUserService.Object;
        var tokenGenerator = _mockTokenGenerator.Object;
        LoginDto loginInput = new () { Username = "badTest", Password = "badTest" };

        // Act
        var result = await controller.LoginUser(tokenGenerator, service, loginInput);

        // Assert
        Assert.IsType<Results<Ok<JwtTokenResponse>, UnauthorizedHttpResult>>(result);

        var unauthorizedResult = (UnauthorizedHttpResult) result.Result;

        Assert.NotNull(unauthorizedResult);
    }

    [Fact]
    public async Task RegisterUserSuccess()
    {
        // Arrange
        _mockUserService.Setup(x => x.RegisterUser(It.IsAny<RegisterDto>())).Returns(async () => new User());
        var service = _mockUserService.Object;
        RegisterDto registerInput = new () { Email = "test", Password = "test", Username = "test" };
        IValidator<RegisterDto> validator = MockValidation.GetPassingValidator<RegisterDto>();

        // Act
        var result = await controller.RegisterUser(service, registerInput, validator);

        // Assert
        Assert.IsType<Created<User>>(result.Result);
    }

    
    [Fact]
    public async Task RegisterUserFail()
    {
        // Arrange
        var service = _mockUserService.Object;
        RegisterDto registerInput = new () { Email = "test", Password = "test", Username = "test" };
        IValidator<RegisterDto> validator = MockValidation.GetFailingValidator<RegisterDto>();

        // Act
        var result = await controller.RegisterUser(service, registerInput, validator);

        // Assert
        Assert.IsType<ProblemHttpResult>(result.Result, false);
    }
}
