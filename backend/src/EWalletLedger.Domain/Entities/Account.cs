using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class Account : BaseEntity
{
    public Guid? UserId { get; set; }
    public bool IsSystemAccount { get; set; }
    public string? SystemAccountCode { get; set; }
    public Guid? TierId { get; set; }
    public string Currency { get; set; } = "VND";
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public decimal CurrentBalance { get; set; }
    public byte[] RowVersion { get; set; } = default!;
}
