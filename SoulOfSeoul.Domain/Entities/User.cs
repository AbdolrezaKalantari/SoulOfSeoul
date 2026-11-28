using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string HashPassword { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; } = Gender.NotKnown;
        public UserRole Role { get; set; } = UserRole.user;
        public AccountType AccountType { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiresAt { get; set; }

        public string EmailVerificationToken { get; set; } = string.Empty;
        public DateTime? EmailVerificationTokenExpiresAt { get; set; }

        public ICollection<Token> Tokens { get; set; } = new List<Token>();

    }
}
