namespace EWalletLedger.Domain.Exceptions;

public class DailyLimitExceededException : Exception
{
    public DailyLimitExceededException(Guid accountId, decimal limit)
        : base($"Account {accountId} exceeded daily limit of {limit}.") { }
}
