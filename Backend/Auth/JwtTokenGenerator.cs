using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Backend.Dto;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Backend.Db.Models;
using Backend.Db.Models.Auth;

namespace Backend.Auth;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}

public class JwtTokenGenerator(IConfiguration configuration) : IJwtTokenGenerator
{
    readonly int JWT_EXPIRE_TIME_MINUTES = int.Parse(configuration["Jwt:ExpireTimeMinutes"]!);
    readonly byte[] JWT_SECRET = Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!);
    public string GenerateToken(User user)
    {
        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                { JwtRegisteredClaimNames.Sub, user.Username },
                { "roles", user.Roles.ToList() },
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(JWT_SECRET),
                SecurityAlgorithms.HmacSha256Signature
            ),
            Expires = DateTime.UtcNow.AddMinutes(JWT_EXPIRE_TIME_MINUTES),
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            IssuedAt = DateTime.UtcNow,
            NotBefore = DateTime.UtcNow
        };

        var token = handler.CreateJwtSecurityToken(descriptor);
        return handler.WriteToken(token);
    }
}
