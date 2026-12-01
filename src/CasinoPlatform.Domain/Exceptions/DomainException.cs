namespace CasinoPlatform.Domain.Exceptions;

/// <summary>
/// Porušení business pravidla (např. neplatná sázka). Zpráva je určena pro uživatele.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
