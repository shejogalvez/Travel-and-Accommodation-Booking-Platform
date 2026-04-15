using System.IdentityModel.Tokens.Jwt;
using Backend.Auth;
using Backend.Db.Models;
using Backend.Db.Models.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace Backend.Test.Services;

public class JwtTokenGeneratorTest
{
    private readonly Mock<IConfiguration> _mockConfiguration = new();
    private readonly JwtTokenGenerator _sut;
    private readonly string _testSecret = "ThisIsASecretKeyForJwtTokenGeneration";
    private readonly string _testIssuer = "http://localhost:5155";
    private readonly string _testAudience = "http://localhost:5155";
    private readonly int _expireTimeMinutes = 5;

    public JwtTokenGeneratorTest()
    {
        _mockConfiguration.Setup(x => x["Jwt:Secret"]).Returns(_testSecret);
        _mockConfiguration.Setup(x => x["Jwt:Issuer"]).Returns(_testIssuer);
        _mockConfiguration.Setup(x => x["Jwt:Audience"]).Returns(_testAudience);
        _mockConfiguration.Setup(x => x["Jwt:ExpireTimeMinutes"]).Returns(_expireTimeMinutes.ToString());

        _sut = new JwtTokenGenerator(_mockConfiguration.Object);
    }

    [Fact]
    public void GenerateToken_ShouldReturnValidJwtToken()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_ShouldContainUsernameInSubject()
    {
        // Arrange
        var testUsername = "testuser";
        var user = new User()
        {
            UserId = 1,
            Username = testUsername,
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        var subClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub);
        Assert.NotNull(subClaim);
        Assert.Equal(testUsername, subClaim.Value);
    }

    [Fact]
    public void GenerateToken_ShouldContainRolesClaim()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User | Roles.RootAdmin
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        var rolesClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "roles");
        Assert.NotNull(rolesClaim);
    }

    [Fact]
    public void GenerateToken_ShouldHaveCorrectIssuer()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.NotNull(jwtToken.Issuer);
        Assert.Equal(_testIssuer, jwtToken.Issuer);
    }

    [Fact]
    public void GenerateToken_ShouldHaveCorrectAudience()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.NotNull(jwtToken.Audiences);
        Assert.Contains(_testAudience, jwtToken.Audiences);
    }

    [Fact]
    public void GenerateToken_ShouldHaveExpirationInFuture()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        var afterGeneration = DateTime.UtcNow;

        // Assert
        Assert.True(jwtToken.ValidTo > afterGeneration);
        var expectedExpiration = beforeGeneration.AddMinutes(_expireTimeMinutes);
        var timeDifference = Math.Abs((jwtToken.ValidTo - expectedExpiration).TotalSeconds);
        Assert.True(timeDifference < 5);
    }

    [Fact]
    public void GenerateToken_ShouldHaveIssuedAtClaim()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.True(jwtToken.IssuedAt > DateTime.MinValue);
    }

    [Fact]
    public void GenerateToken_ShouldBeSignedWithHmacSha256()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "testuser",
            Email = "test@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.User
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.Equal("HS256", jwtToken.SignatureAlgorithm);
    }

    [Fact]
    public void GenerateToken_DifferentUsersShouldGenerateDifferentTokens()
    {
        // Arrange
        var user1 = new User()
        {
            UserId = 1,
            Username = "user1",
            Email = "user1@example.com",
            HashedPassword = "hashedpassword1",
            Roles = Roles.User
        };
        var user2 = new User()
        {
            UserId = 2,
            Username = "user2",
            Email = "user2@example.com",
            HashedPassword = "hashedpassword2",
            Roles = Roles.User
        };

        // Act
        var token1 = _sut.GenerateToken(user1);
        var token2 = _sut.GenerateToken(user2);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken1 = handler.ReadJwtToken(token1);
        var jwtToken2 = handler.ReadJwtToken(token2);

        // Assert
        Assert.NotEqual(token1, token2);
        Assert.NotEqual(
            jwtToken1.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub)?.Value,
            jwtToken2.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub)?.Value
        );
    }

    [Fact]
    public void GenerateToken_WithAdminRole_ShouldIncludeRoleInToken()
    {
        // Arrange
        var user = new User()
        {
            UserId = 1,
            Username = "admin",
            Email = "admin@example.com",
            HashedPassword = "hashedpassword",
            Roles = Roles.RootAdmin
        };

        // Act
        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        var rolesClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "roles");
        Assert.NotNull(rolesClaim);
    }
}
