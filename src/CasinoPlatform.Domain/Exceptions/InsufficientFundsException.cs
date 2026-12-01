namespace CasinoPlatform.Domain.Exceptions;

public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException(decimal balance, decimal required)
        : base($"Nedostatek prostředků. Zůstatek: {balance:N2}, požadováno: {required:N2}.")
    {
        Balance = balance;
        Required = required;
    }

    public decimal Balance { get; }

    public decimal Required { get; }
}
