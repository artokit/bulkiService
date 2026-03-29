namespace BulkiService.Application.Auth.Services;

public static class HashPassword
{
    public static string Hash(string plainPassword) => BCrypt.Net.BCrypt.HashPassword(plainPassword);

    public static bool Verify(string plainPassword, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(plainPassword, passwordHash);
}
