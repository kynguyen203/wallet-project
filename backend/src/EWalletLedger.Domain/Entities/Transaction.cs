using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class Transaction : BaseEntity
{
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Initiated;
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public string? ReferenceId { get; set; }
    public string? PaymentProvider { get; set; }
    public Guid? ReversalOfTransactionId { get; set; }
    public Guid? BillProviderId { get; set; }
    public string? Description { get; set; }
}
