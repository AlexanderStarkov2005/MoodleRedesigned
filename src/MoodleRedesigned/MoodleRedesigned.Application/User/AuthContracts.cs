namespace MoodleRedesigned.Application.User;

public sealed record AuthTokens(Guid UserId, string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc);

public sealed record UserProfileDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Language,
    string TimeZone,
    IList<string> Roles,
    DateTime? FirstLoginAtUtc,
    DateTime? LastLoginAtUtc);

public sealed record UserSessionDto(
    Guid Id,
    DateTime CreatedAtUtc,
    DateTime LastSeenAtUtc,
    DateTime ExpiresAtUtc,
    string? IpAddress,
    string? UserAgent,
    bool IsCurrent);