using System;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

// Không kế thừa BaseEntity vì bảng chỉ có SubmittedAt, không có CreatedAt
public class KycVerification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string FullName { get; set; } = default!;
    public string IdNumber { get; set; } = default!;
    public string IdCardFrontImageUrl { get; set; } = default!;
    public string IdCardBackImageUrl { get; set; } = default!;
    public string? SelfieImageUrl { get; set; }
    public KycStatus Status { get; set; } = KycStatus.Pending;
    public string? RejectReason { get; set; }
    public Guid? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
