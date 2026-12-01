using CasinoPlatform.Domain.Exceptions;

namespace CasinoPlatform.Domain.Games;

/// <summary>
/// Stav herní plochy Mines (5×5). Ukládá se jako JSON do <see cref="Entities.ActiveGame.GameState"/>.
/// </summary>
public class MinesBoard
{
    public List<int> MinePositions { get; set; } = new();

    public List<int> RevealedPositions { get; set; } = new();

    public int SafeTilesLeft => MinesRules.GridSize - MinePositions.Count - RevealedPositions.Count;

    public static MinesBoard Create(IEnumerable<int> minePositions)
    {
        var mines = minePositions.Distinct().ToList();
        if (mines.Any(p => p < 0 || p >= MinesRules.GridSize))
            throw new DomainException("Neplatná pozice miny.");

        MinesRules.ValidateMineCount(mines.Count);
        return new MinesBoard { MinePositions = mines };
    }

    public bool IsMine(int position) => MinePositions.Contains(position);

    public bool IsRevealed(int position) => RevealedPositions.Contains(position);

    /// <summary>Odkryje pole. Vrací true, pokud bylo bezpečné.</summary>
    public bool Reveal(int position)
    {
        if (position < 0 || position >= MinesRules.GridSize)
            throw new DomainException("Neplatné políčko.");
        if (IsRevealed(position))
            throw new DomainException("Políčko už je odkryté.");

        if (IsMine(position))
            return false;

        RevealedPositions.Add(position);
        return true;
    }
}
