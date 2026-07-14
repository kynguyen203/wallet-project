using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class BillProvider : BaseEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public BillCategory Category { get; set; }
}
