using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BulkiService.Application.Auth.Common.Interfaces;
using BulkiService.Infrastructure.Auth.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BulkiService.Infrastructure.Auth.Services;

public sealed class JwtTokenPairGenerator(IOptions<JwtOptions> options) : ITokenPairGenerator
{
    private readonly JwtOptions _jwt = options.Value;

    public (string AccessToken, string RefreshToken) CreateToken(Guid userId, string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var handler = new JwtSecurityTokenHandler();

        var claims = new Claim[] {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email)
        };
        
        var accessToken = handler.WriteToken(CreateJwt(
            credentials,
            claims,
            DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes)));

        var refreshToken = handler.WriteToken(CreateJwt(
            credentials,
            claims,
            DateTime.UtcNow.AddMinutes(_jwt.RefreshTokenMinutes)));

        return (accessToken, refreshToken);
    }

    private JwtSecurityToken CreateJwt(SigningCredentials credentials, Claim[] claims, DateTime expiresUtc)
    {
        return new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresUtc,
            signingCredentials: credentials);
    }
}
