namespace EWalletLedger.Domain.Entities;

// Composite key (AccountId, UsageDate) cấu hình trong DailyUsageConfiguration
public class DailyUsage
{
    public Guid AccountId { get; set; }
    public DateOnly UsageDate { get; set; }
    public decimal TotalAmountUsed { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
