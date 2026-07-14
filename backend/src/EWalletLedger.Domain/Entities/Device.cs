using EWalletLedger.Domain.Common;

namespace EWalletLedger.Domain.Entities;

public class Device : BaseEntity
{
    public Guid UserId { get; set; }
    public string DeviceFingerprint { get; set; } = default!;
    public string? DeviceName { get; set; }
    public string RefreshTokenHash { get; set; } = default!;
    public string IpAddress { get; set; } = default!;
    public string? UserAgent { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime LastActiveAt { get; set; } = DateTime.UtcNow;
}
