namespace CasinoPlatform.Domain.Interfaces;

/// <summary>
/// Potvrzení všech změn provedených přes repozitáře v rámci jednoho požadavku (jedné transakce).
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
