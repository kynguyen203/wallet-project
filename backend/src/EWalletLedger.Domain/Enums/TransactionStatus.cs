namespace EWalletLedger.Domain.Enums;

public enum TransactionStatus
{
    Initiated,
    Pending,
    OtpPending,
    RiskScored,
    Processing,
    HeldForReview,
    Completed,
    Failed,
    Rejected
}
