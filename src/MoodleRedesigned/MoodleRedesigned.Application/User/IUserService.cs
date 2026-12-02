using FluentResults;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Application.User;

public interface IUserService
{
    Task<Result<LoginInfoDto>> RegisterAsync(FullName fullName, string email, string password);

    Task<Result<AuthTokens>> LoginAsync(string email, string password, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default);

    Task<Result<AuthTokens>> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default);

    Task<Result> LogoutAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyCollection<UserSessionDto>>> GetSessionsAsync(Guid userId, string? refreshToken,
        CancellationToken cancellationToken = default);

    Task<Result<UserProfileDto>> GetProfileAsync(Guid userId);

    Task<Result<UserProfileDto>> UpdateProfileAsync(Guid userId, string firstName, string lastName, string language,
        string timeZone);

    Task<Result<AuthTokens>> CreateGuestSessionAsync(string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default);

    Task<Result<string>> CreateQrTokenAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<AuthTokens>> ExchangeQrTokenAsync(string qrToken, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default);

    Task<Result> RequestPasswordResetAsync(string email);
    Task<Result> ResetPasswordAsync(string email, string token, string newPassword);
}