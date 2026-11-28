namespace SoulOfSeoul.Application.Interfaces
{
    public interface IEmailSender
    {
        Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
        Task SendWelcomeToApp(string to, string username, bool ishtml = true, CancellationToken cancellationToken = default);
        Task SendVerificationEmailAsync(string toEmail, string username, string verificationToken, CancellationToken cancellationToken = default);
        Task SendForgotPasswordEmailAsync(string toEmail, string username, string rawToken, CancellationToken cancellationToken = default);
        Task SendChangePasswordEmailAsync(string toEmail, string username, CancellationToken cancellationToken = default);
        Task SendAdminReplyEmailAsync(string toEmail, string username, string Reply, string originalSubject, CancellationToken cancellationToken = default);
    }
}
