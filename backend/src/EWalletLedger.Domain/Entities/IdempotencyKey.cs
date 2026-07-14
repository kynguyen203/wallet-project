namespace EWalletLedger.Domain.Entities;

public class IdempotencyKey
{
    public string Key { get; set; } = default!;
    public Guid TransactionId { get; set; }
    public string RequestHash { get; set; } = default!;
    public string ResponseBody { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
