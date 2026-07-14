namespace EWalletLedger.Domain.Exceptions;

public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(Guid accountId)
        : base($"Account {accountId} does not have sufficient balance.") { }
}
