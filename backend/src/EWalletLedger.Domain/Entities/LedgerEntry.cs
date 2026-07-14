using EWalletLedger.Domain.Common;

namespace EWalletLedger.Domain.Entities;

public class LedgerEntry : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid TransactionId { get; set; }
    public string EntryType { get; set; } = default!;  // Debit, Credit
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
}
