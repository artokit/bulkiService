namespace BulkiService.Infrastructure.Auth.Models;

public sealed record AuthTokenPair(string AccessToken, string RefreshToken);
