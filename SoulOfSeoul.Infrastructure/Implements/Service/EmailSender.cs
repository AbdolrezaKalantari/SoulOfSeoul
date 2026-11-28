using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SoulOfSeoul.Application.Common;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using System.Net;
namespace SoulOfSeoul.Infrastructure.Implements.Service
{
    public class EmailSender : Application.Interfaces.IEmailSender
    {
        #region Ctor
        private readonly SmtpSettings _smtpSettings;
        private readonly AppSettings _clientSettings;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IUnitOfWork _unitOfWork;
        public EmailSender(IOptions<SmtpSettings> smtpSetting, IEmailTemplateService emailTemplate, IUnitOfWork unitOfWork, IOptions<AppSettings> appSetting)
        {
            _smtpSettings = smtpSetting.Value;
            _unitOfWork = unitOfWork;
            _emailTemplateService = emailTemplate;
            _clientSettings = appSetting.Value;
        }
        #endregion

        #region Send Email Method
        public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
        {
            var emailLog = new EmailLog
            {
                Id = Guid.NewGuid(),
                Receiver = to,
                Subject = subject,
                Body = body,
                Status = EmailStatus.Pending,
                SentAttempts = 1,
                CreatedAt = DateTime.UtcNow,
            };

            await _unitOfWork.EmailLogReposirory.AddAsync(emailLog, cancellationToken);
            await _unitOfWork.CompleteAsync();

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_smtpSettings.SenderName, _smtpSettings.SenderEmail));
                message.To.Add(new MailboxAddress(to, to));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder();
                if (isHtml)
                {
                    bodyBuilder.HtmlBody = body;
                }
                else
                {
                    bodyBuilder.TextBody = body;
                }
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();

                await client.ConnectAsync(
                _smtpSettings.Host,
                _smtpSettings.Port,
                _smtpSettings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
                cancellationToken
            );

                if (!string.IsNullOrEmpty(_smtpSettings.Username))
                {
                    await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password, cancellationToken);
                }

                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                emailLog.Status = EmailStatus.Sent;
                emailLog.SentAt = DateTime.UtcNow;
                await _unitOfWork.CompleteAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                // Failed Log in Db
                emailLog.Status = EmailStatus.Failed;
                emailLog.ErrorMessage = ex.Message;
                await _unitOfWork.CompleteAsync(cancellationToken);

                return false;
            }
        }

        #endregion

        #region SendWelcomeToApp
        public async Task SendWelcomeToApp(string to, string username, bool ishtml = true, CancellationToken cancellationToken = default)
        {
            string baseUrl = _clientSettings.FrontendBaseUrl.TrimEnd('/');
            var replacements = new Dictionary<string, string>
            {
                {"Username",username},
                {"Year",DateTime.UtcNow.Year.ToString() },
                {"LoginLink", $"{baseUrl}/login"},
            };
            var htmlBody = await _emailTemplateService.RenderTemplateAsync("WelcomeToApp", replacements);
            await SendEmailAsync(to, "به وب سایت سئول خوش آمدید", htmlBody, isHtml: true, cancellationToken);
        }
        #endregion

        #region SendVerificationEmailAsync

        public async Task SendVerificationEmailAsync(string toEmail, string username, string verificationToken, CancellationToken cancellationToken = default)
        {
            var baseUrl = _clientSettings.FrontendBaseUrl.TrimEnd('/');
            var verificationLink = $"{baseUrl}/verify-email?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(verificationToken)}";
            var replacements = new Dictionary<string, string>
    {
        {"username", username},
        {"VerificationLink", verificationLink},
        {"Year", DateTime.UtcNow.Year.ToString()}
    };
            var htmlBody = await _emailTemplateService.RenderTemplateAsync("VerifyEmail", replacements);
            await SendEmailAsync(toEmail, "تایید آدرس ایمیل", htmlBody, isHtml: true, cancellationToken);
        }

        #endregion

        #region SendForgotPasswordEmailAsync

        public async Task SendForgotPasswordEmailAsync(string toEmail, string username, string rawToken, CancellationToken cancellationToken = default)
        {
            var baseUrl = _clientSettings.FrontendBaseUrl.TrimEnd('/');
            var resetLink = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(rawToken)}";

            var replacements = new Dictionary<string, string>
    {
        {"username", username},
        {"ResetLink", resetLink},
        {"Year", DateTime.UtcNow.Year.ToString()}
    };

            var htmlBody = await _emailTemplateService.RenderTemplateAsync("forgotpasswordEmail", replacements);

            await SendEmailAsync(toEmail, "فراموشی رمز عبور", htmlBody, true, cancellationToken);
        }

        #endregion

        #region SendChangePasswordEmailAsync
        public async Task SendChangePasswordEmailAsync(string toEmail, string username, CancellationToken cancellationToken = default)
        {
            var replasements = new Dictionary<string, string>
            {
                {"username",username },
                {"Year",DateTime.UtcNow.Year.ToString() }
            };
            var htmlBody = await _emailTemplateService.RenderTemplateAsync("ChangePassword", replasements);

            await SendEmailAsync(toEmail, "هشدار تغییر رمز", htmlBody, true, cancellationToken);
        }
        #endregion

        #region SendAdminReplyEmailAsync
        public async Task SendAdminReplyEmailAsync(string toEmail, string username, string Reply, string originalSubject, CancellationToken cancellationToken = default)
        {
            var replacement = new Dictionary<string, string>
        {
        { "username", WebUtility.HtmlEncode(username) },
        { "OriginalSubject", WebUtility.HtmlEncode(originalSubject) },
        { "ReplyText", Reply },
        { "Year", DateTime.UtcNow.Year.ToString() }
         };

            var htmlBody = await _emailTemplateService.RenderTemplateAsync("AdminReply", replacement);
            await SendEmailAsync(toEmail, "پاسخ به پیام شما", htmlBody, true, cancellationToken);
        }

        #endregion
    }
}
