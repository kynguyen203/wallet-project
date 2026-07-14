using EWalletLedger.Domain.Common;

namespace EWalletLedger.Domain.Entities;

public class LoginHistory : BaseEntity
{
    public Guid UserId { get; set; }
    public string IpAddress { get; set; } = default!;
    public string? DeviceInfo { get; set; }
    public bool Success { get; set; }
}
