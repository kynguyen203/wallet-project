using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class SuspiciousActivityFlag : BaseEntity
{
    public Guid TransactionId { get; set; }
    public string RuleTriggered { get; set; } = default!;
    public int RiskScore { get; set; }
    public SuspiciousFlagStatus Status { get; set; } = SuspiciousFlagStatus.Open;
    public Guid? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
