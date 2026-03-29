using FluentResults;

namespace BulkiService.Domain.Users.Errors;

public static class UserErrors
{
    public static Error IncorrectEmailOrPassword { get; } = new ("Неверный логин или пароль");
    public static Error UserIsExisted { get; } = new ("Пользователь с данным email уже есть в системе");
}
