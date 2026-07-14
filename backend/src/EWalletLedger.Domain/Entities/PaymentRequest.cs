using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class PaymentRequest : BaseEntity
{
    public Guid RequesterAccountId { get; set; }
    public decimal? Amount { get; set; }
    public string QrPayload { get; set; } = default!;
    public PaymentRequestStatus Status { get; set; } = PaymentRequestStatus.Pending;
    public Guid? PaidByTransactionId { get; set; }
    public DateTime ExpiresAt { get; set; }
}
