using BulkiService.Domain.Users.Entities;

namespace BulkiService.Application.Users.Common.Interfaces.Persistence.Repositories;

public interface IUserRepository
{
    Task<User> CreateAsync(User user, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}