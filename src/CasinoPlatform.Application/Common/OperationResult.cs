namespace CasinoPlatform.Application.Common;

/// <summary>Výsledek operace bez návratové hodnoty (úspěch / seznam chyb).</summary>
public class OperationResult
{
    protected OperationResult(bool succeeded, IEnumerable<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors.ToList();
    }

    public bool Succeeded { get; }

    public IReadOnlyList<string> Errors { get; }

    public static OperationResult Success() => new(true, Array.Empty<string>());

    public static OperationResult Failure(params string[] errors) => new(false, errors);

    public static OperationResult Failure(IEnumerable<string> errors) => new(false, errors);
}
