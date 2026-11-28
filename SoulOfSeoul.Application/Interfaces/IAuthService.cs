using SoulOfSeoul.Application.DTOs.Auth;

namespace SoulOfSeoul.Application.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResultDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    Task<Result> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<Result> VerifyEmailAsync(string email, string token, CancellationToken cancellationToken = default);
    Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Result<LoginResultDto>> RefreshAsync(RefreshDto dto, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordDto dto, CancellationToken cancellationToken = default);
    Task<Result> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default);
    Task<Result> ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken = default);
    Task<Result> LogoutAsync(string rawRefreshToken, CancellationToken cancellationToken = default);
}
