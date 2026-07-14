using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class OtpCode : BaseEntity
{
    public Guid UserId { get; set; }
    public string CodeHash { get; set; } = default!;
    public OtpPurpose Purpose { get; set; }
    public bool IsUsed { get; set; }
    public DateTime ExpiresAt { get; set; }
}
