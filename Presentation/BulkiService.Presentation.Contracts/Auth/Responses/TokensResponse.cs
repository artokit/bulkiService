using BulkiService.Application.Auth.Common;
using Mapster;

namespace Presentation.Contracts.Auth.Responses;

[AdaptFrom(typeof(TokensResult))]
public class TokensResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}