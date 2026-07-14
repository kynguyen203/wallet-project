namespace EWalletLedger.Domain.Exceptions;

public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(Guid accountId)
        : base($"Account {accountId} was modified by another transaction. Retry needed.") { }
}
