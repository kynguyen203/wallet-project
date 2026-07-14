using EWalletLedger.Domain.Common;

namespace EWalletLedger.Domain.Entities;

public class AccountTier : BaseEntity
{
    public string TierName { get; set; } = default!;
    public decimal DailyLimit { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal MaxBalance { get; set; }
}
