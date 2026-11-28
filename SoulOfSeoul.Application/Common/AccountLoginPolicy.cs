using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.Common
{
    public static class AccountLoginPolicy
    {
        public static int GetMaxAllowedSessions(this AccountType accountType) => accountType switch
        {
            AccountType.Vip => 5,
            AccountType.premium => 3,
            _ => 1
        };
    }
}
