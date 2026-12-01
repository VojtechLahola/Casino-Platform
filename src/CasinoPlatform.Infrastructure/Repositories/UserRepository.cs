using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.UserName!.Contains(term) || u.Email!.Contains(term));
        }

        return await query.OrderBy(u => u.UserName).ToListAsync(cancellationToken);
    }
}
