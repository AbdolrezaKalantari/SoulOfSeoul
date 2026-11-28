using Hangfire;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using SoulOfSeoul.Application.DTOs.Auth;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SoulOfSeoul.Application.Implementations;

public sealed class AuthService(
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IPasswordHasher passwordHasher,
    IBackgroundJobClient backgroundJobs,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<Result<LoginResultDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken)
    {

        var user = await unitOfWork.UserRepository.GetByIdentifierAsync(dto.Identifier, cancellationToken);
        if (user == null || !passwordHasher.VerifyPassword(dto.Password, user.HashPassword))
        {
            logger.LogWarning("Failed login attempt for identifier {Identifier} due to invalid credentials.", dto.Identifier);
            return Result<LoginResultDto>.Failure("نام کاربری یا رمز عبور اشتباه است", ErrorType.Unauthorized, ErrorCodes.Unauthorized);
        }
        var currentActiveCount = await unitOfWork.TokenRepository.CountActiveTokensByUserAsync(user.Id, cancellationToken);

        if (currentActiveCount >= AccountLoginPolicy.GetMaxAllowedSessions(user.AccountType))
        {
            await unitOfWork.TokenRepository.RemoveOldestTokenAsync(user.Id, cancellationToken);
        }

        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();
        var tokenEntity = new Token
        {
            UserId = user.Id,
            RefreshTokenHash = HashToken(refreshToken),
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await unitOfWork.TokenRepository.AddAsync(tokenEntity, cancellationToken);
        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Login failed for user {UserId}", user.Id);
            return Result<LoginResultDto>.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        return Result<LoginResultDto>.Success(new LoginResultDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        });
    }


    public async Task<Result> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken)
    {
        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.UserRepository.ExistsByUsernameOrEmailAsync(username, email, cancellationToken))
        {
            return Result.Failure("نام کاربری یا ایمیل از قبل ثبت شده است.", ErrorType.Conflict, ErrorCodes.UserAlreadyExists);
        }

        var user = new User
        {
            Username = username,
            Email = email,
            HashPassword = passwordHasher.HashPassword(dto.Password),
            Role = UserRole.user,
            AccountType = AccountType.Standard
        };
        var rawToken = AssignEmailVerificationToken(user);

        await unitOfWork.UserRepository.AddAsync(user, cancellationToken);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
            backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendWelcomeToApp(email, username, true, CancellationToken.None));
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Result.Failure("نام کاربری یا ایمیل از قبل ثبت شده است.", ErrorType.Conflict, ErrorCodes.UserAlreadyExists);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Register failed for {Username}", username);
            return Result.Failure("خطایی در ثبت رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        try
        {
            backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendVerificationEmailAsync(email, username, rawToken, CancellationToken.None));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Sending verification email failed for {Email}", email);
            return Result.Failure("ارسال ایمیل تأیید با خطا مواجه شد، لطفاً از صفحه ارسال مجدد استفاده کنید.", ErrorType.Internal, ErrorCodes.EmailSendFailed);
        }

        return Result.Success();
    }


    public async Task<Result> VerifyEmailAsync(string email, string token, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await unitOfWork.UserRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        var invalid = Result.Failure("لینک تأیید نامعتبر یا منقضی شده است.", ErrorType.Validation, ErrorCodes.TokenInvalid);

        if (user is null || user.IsEmailVerified)
            return invalid;

        if (string.IsNullOrEmpty(user.EmailVerificationToken) ||
            user.EmailVerificationTokenExpiresAt is null ||
            user.EmailVerificationTokenExpiresAt < DateTime.UtcNow)
            return invalid;

        var incomingHash = Encoding.UTF8.GetBytes(HashToken(token));
        var storedHash = Encoding.UTF8.GetBytes(user.EmailVerificationToken);

        if (!CryptographicOperations.FixedTimeEquals(incomingHash, storedHash))
            return invalid;

        user.IsEmailVerified = true;
        user.EmailVerificationToken = string.Empty;
        user.EmailVerificationTokenExpiresAt = null;
        unitOfWork.UserRepository.Update(user);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Email verification failed for user {UserId}", user.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        return Result.Success();
    }



    public async Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await unitOfWork.UserRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || user.IsEmailVerified)
            return Result.Success();

        var rawToken = AssignEmailVerificationToken(user);
        unitOfWork.UserRepository.Update(user);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Resend verification failed for user {UserId}", user.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        try
        {
            backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendVerificationEmailAsync(email, user.Username, rawToken, CancellationToken.None));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Sending verification email failed for user {UserId}", user.Id);
            return Result.Failure("ارسال ایمیل با خطا مواجه شد، لطفاً بعداً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.EmailSendFailed);
        }

        return Result.Success();
    }


    public async Task<Result<LoginResultDto>> RefreshAsync(RefreshDto dto, CancellationToken cancellationToken)
    {
        ClaimsPrincipal principal;
        try
        {
            principal = tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
        }
        catch
        {
            return Result<LoginResultDto>.Failure("توکن نامعتبر است.", ErrorType.Unauthorized, ErrorCodes.Unauthorized);
        }

        var userIdValue = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                          ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
            return Result<LoginResultDto>.Failure("توکن نامعتبر است.", ErrorType.Unauthorized, ErrorCodes.Unauthorized);

        var hash = HashToken(dto.RefreshToken);
        var stored = await unitOfWork.TokenRepository.GetActiveByRefreshTokenAsync(hash, cancellationToken);

        if (stored is null || stored.UserId != userId || !stored.IsActive || stored.ExpiresAt < DateTime.UtcNow)
            return Result<LoginResultDto>.Failure("توکن نامعتبر است.", ErrorType.Unauthorized, ErrorCodes.Unauthorized);

        var user = await unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result<LoginResultDto>.Failure("توکن نامعتبر است.", ErrorType.Unauthorized, ErrorCodes.Unauthorized);

        var newAccess = tokenService.GenerateAccessToken(user);
        var newRefresh = tokenService.GenerateRefreshToken();

        stored.RefreshTokenHash = HashToken(newRefresh);
        stored.ExpiresAt = DateTime.UtcNow.AddDays(7);

        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<LoginResultDto>.Success(new LoginResultDto
        {
            AccessToken = newAccess,
            RefreshToken = newRefresh
        });
    }



    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("کاربری با چنین مشخصات یافت نشد", ErrorType.NotFound, ErrorCodes.NotFound);

        if (!passwordHasher.VerifyPassword(dto.OldPassword, user.HashPassword))
            return Result.Failure("رمز عبور فعلی نادرست است", ErrorType.Validation, ErrorCodes.PasswordMismatch);

        if (passwordHasher.VerifyPassword(dto.NewPassword, user.HashPassword))
            return Result.Failure("رمز عبور جدید نمی‌تواند با رمز عبور فعلی یکسان باشد", ErrorType.Validation, ErrorCodes.PasswordSameAsOld);

        user.HashPassword = passwordHasher.HashPassword(dto.NewPassword);
        unitOfWork.UserRepository.Update(user);

        var activeTokens = await unitOfWork.TokenRepository.GetActiveByUserIdAsync(user.Id, cancellationToken);
        foreach (var token in activeTokens)
            unitOfWork.TokenRepository.DeactiveToken(token);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Password change failed for user {UserId}", user.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendChangePasswordEmailAsync(user.Email, user.Username, CancellationToken.None));

        return Result.Success();
    }




    public async Task<Result> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        var invalid = Result.Failure("لیک بازیابی نامعتبر است یا منقضی شده است", ErrorType.Validation, ErrorCodes.TokenInvalid);
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || string.IsNullOrEmpty(user.PasswordResetToken) || user.PasswordResetTokenExpiresAt < DateTime.UtcNow)
        {
            return invalid;
        }
        var incoming = Encoding.UTF8.GetBytes(HashToken(dto.Token));
        var stored = Encoding.UTF8.GetBytes(user.PasswordResetToken);
        if (!CryptographicOperations.FixedTimeEquals(incoming, stored))
            return invalid;

        user.HashPassword = passwordHasher.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAt = null;
        unitOfWork.UserRepository.Update(user);

        var activeTokens = await unitOfWork.TokenRepository.GetActiveByUserIdAsync(user.Id, cancellationToken);
        foreach (var token in activeTokens)
        {
            unitOfWork.TokenRepository.DeactiveToken(token);
        }

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Reset password failed for user {UserId}", user.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }
        return Result.Success();
    }


    public async Task<Result> ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null)
            return Result.Success();
        var rawToken = GenerateToken();
        user.PasswordResetToken = HashToken(rawToken);
        user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(20);

        unitOfWork.UserRepository.Update(user);
        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Forgot password failed for user {UserId}", user.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        try
        {
            backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendForgotPasswordEmailAsync(email, user.Username, rawToken, CancellationToken.None));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Sending reset email failed for user {UserId}", user.Id);
        }

        return Result.Success();
    }

    private static string GenerateToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private static string AssignEmailVerificationToken(User user)
    {
        var rawToken = GenerateToken();
        user.EmailVerificationToken = HashToken(rawToken);
        user.EmailVerificationTokenExpiresAt = DateTime.UtcNow.AddHours(12);
        return rawToken;
    }

    private static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static bool IsUniqueViolation(DbUpdateException ex) => ex.InnerException is SqlException { Number: 2601 or 2627 };



    public async Task<Result> LogoutAsync(string rawRefreshToken, CancellationToken cancellationToken)
    {
        var hash = HashToken(rawRefreshToken);
        var token = await unitOfWork.TokenRepository.GetActiveByRefreshTokenAsync(hash, cancellationToken);
        if (token is null)
            return Result.Success();

        unitOfWork.TokenRepository.DeactiveToken(token);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Logout failed for token {TokenId}", token.Id);
            return Result.Failure("خطایی رخ داد، لطفاً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.InternalError);
        }

        return Result.Success();
    }
}
