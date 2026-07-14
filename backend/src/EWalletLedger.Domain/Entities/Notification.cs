using EWalletLedger.Domain.Common;

namespace EWalletLedger.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Body { get; set; } = default!;
    public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
}
