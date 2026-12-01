using CasinoPlatform.Domain.Entities;

namespace CasinoPlatform.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<IReadOnlyList<User>> SearchAsync(string? search, CancellationToken cancellationToken = default);
}
