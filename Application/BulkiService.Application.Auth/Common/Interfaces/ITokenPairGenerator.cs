namespace BulkiService.Application.Auth.Common.Interfaces;

public interface ITokenPairGenerator
{
    (string AccessToken, string RefreshToken) CreateToken(Guid userId, string email);
}
