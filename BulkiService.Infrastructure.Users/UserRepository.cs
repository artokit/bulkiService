using BulkiService.Application.Users.Common.Interfaces.Persistence.Repositories;
using BulkiService.Domain.Users.Entities;
using BulkiService.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace BulkiService.Infrastructure.Users;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Set<User>().Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
