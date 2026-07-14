using EWalletLedger.Domain.Common;
using EWalletLedger.Domain.Enums;

namespace EWalletLedger.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; } = UserRole.Customer;
}
