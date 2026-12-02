using System.Security.Cryptography;
using System.Text;
using FluentResults;
using Core.Common.Errors;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MoodleRedesigned.Application.User;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Infrastructure;

internal sealed class IdentityService(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    MoodleRedesignedContext db,
    IAccessTokenGenerator tokenGenerator,
    IEmailSender emailSender,
    IConfiguration configuration) : IUserService
{
    private static readonly TimeSpan RefreshLifetime = TimeSpan.FromDays(30);

    public async Task<Result<LoginInfoDto>> RegisterAsync(FullName fullName, string email, string password)
    {
        var user = new AppUser
            { Email = email.Trim(), UserName = email.Trim(), FullName = fullName, Language = "ru", TimeZone = "UTC" };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            return Result.Fail(AppError.Validation(string.Join("; ", result.Errors.Select(e => e.Description))));
        return Result.Ok(new LoginInfoDto { UserId = user.Id, AccessToken = await CreateAccessToken(user) });
    }

    public async Task<Result<AuthTokens>> LoginAsync(string email, string password, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default)
    {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null || !(await signIn.CheckPasswordSignInAsync(user, password, true)).Succeeded)
            return Result.Fail(AppError.Unauthorized("Неверный email или пароль"));
        var now = DateTime.UtcNow;
        user.FirstLoginAtUtc ??= now;
        user.LastLoginAtUtc = now;
        await users.UpdateAsync(user);
        return Result.Ok(await CreateSession(user, ipAddress, userAgent, cancellationToken));
    }

    public async Task<Result<AuthTokens>> CreateGuestSessionAsync(string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default)
    {
        const string email = "guest@moodle.local";
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new AppUser
            {
                UserName = email, Email = email, EmailConfirmed = true,
                FullName = new FullName { FirstName = "Гость", LastName = "" }, Language = "ru", TimeZone = "UTC"
            };
            var created = await users.CreateAsync(user);
            if (!created.Succeeded) return Result.Fail(string.Join("; ", created.Errors.Select(e => e.Description)));
            var role = await users.AddToRoleAsync(user, "Guest");
            if (!role.Succeeded) return Result.Fail(AppError.Validation("Гостевая роль не настроена"));
        }

        return Result.Ok(await CreateSession(user, ipAddress, userAgent, cancellationToken));
    }

    public async Task<Result<AuthTokens>> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default)
    {
        var session = await db.UserSessions.Include(x => x.User)
            .SingleOrDefaultAsync(x => x.RefreshTokenHash == Hash(refreshToken), cancellationToken);
        var now = DateTime.UtcNow;
        if (session?.User is null || !session.IsActive(now))
            return Result.Fail(AppError.Unauthorized("Refresh token недействителен или отозван"));
        session.RevokedAtUtc = now;
        return Result.Ok(await CreateSession(session.User, ipAddress ?? session.IpAddress,
            userAgent ?? session.UserAgent, cancellationToken));
    }

    public async Task<Result> LogoutAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var s = await db.UserSessions.SingleOrDefaultAsync(x => x.Id == sessionId && x.UserId == userId,
            cancellationToken);
        if (s is not null) s.RevokedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }

    public async Task<Result<IReadOnlyCollection<UserSessionDto>>> GetSessionsAsync(Guid userId, string? refreshToken,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var rows = await db.UserSessions.AsNoTracking()
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > now)
            .OrderByDescending(x => x.LastSeenAtUtc).ToListAsync(cancellationToken);
        var hash = string.IsNullOrEmpty(refreshToken) ? null : Hash(refreshToken);
        return Result.Ok<IReadOnlyCollection<UserSessionDto>>(rows.Select(x => new UserSessionDto(x.Id, x.CreatedAtUtc,
            x.LastSeenAtUtc, x.ExpiresAtUtc, x.IpAddress, x.UserAgent, x.RefreshTokenHash == hash)).ToArray());
    }

    public async Task<Result<UserProfileDto>> GetProfileAsync(Guid userId)
    {
        var u = await users.FindByIdAsync(userId.ToString());
        return u is null ? Result.Fail("Пользователь не найден") : Result.Ok(await Profile(u));
    }

    public async Task<Result<UserProfileDto>> UpdateProfileAsync(Guid id, string first, string last, string language,
        string timeZone)
    {
        if (language is not ("ru" or "en")) return Result.Fail("Язык должен быть ru или en");
        try
        {
            _ = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        }
        catch (TimeZoneNotFoundException)
        {
            return Result.Fail("Неизвестный часовой пояс");
        }

        var u = await users.FindByIdAsync(id.ToString());
        if (u is null) return Result.Fail(AppError.NotFound("Пользователь не найден"));
        u.FullName = new FullName { FirstName = first.Trim(), LastName = last.Trim() };
        u.Language = language;
        u.TimeZone = timeZone;
        var r = await users.UpdateAsync(u);
        return r.Succeeded
            ? Result.Ok(await Profile(u))
            : Result.Fail(string.Join("; ", r.Errors.Select(e => e.Description)));
    }

    public async Task<Result<string>> CreateQrTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (await users.FindByIdAsync(userId.ToString()) is null)
            return Result.Fail(AppError.NotFound("Пользователь не найден"));
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        db.QrLoginTokens.Add(new QrLoginToken
        {
            UserId = userId, TokenHash = Hash(token), CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10)
        });
        await db.SaveChangesAsync(cancellationToken);
        return Result.Ok(token);
    }

    public async Task<Result<AuthTokens>> ExchangeQrTokenAsync(string qrToken, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default)
    {
        var row = await db.QrLoginTokens.Include(x => x.User)
            .SingleOrDefaultAsync(x => x.TokenHash == Hash(qrToken), cancellationToken);
        var now = DateTime.UtcNow;
        if (row?.User is null || row.ConsumedAtUtc is not null || row.ExpiresAtUtc <= now)
            return Result.Fail(AppError.Unauthorized("QR-токен недействителен или истёк"));
        row.ConsumedAtUtc = now;
        return Result.Ok(await CreateSession(row.User, ipAddress, userAgent, cancellationToken));
    }

    public async Task<Result> RequestPasswordResetAsync(string email)
    {
        var u = await users.FindByEmailAsync(email.Trim());
        if (u is not null)
        {
            var token = await users.GeneratePasswordResetTokenAsync(u);
            var baseUrl = configuration["Identity:FrontendBaseUrl"]?.TrimEnd('/') ?? "http://localhost:3000";
            await emailSender.SendPasswordResetAsync(u.Email!,
                $"{baseUrl}/reset-password?email={Uri.EscapeDataString(u.Email!)}&token={Uri.EscapeDataString(token)}");
        }

        return Result.Ok();
    }

    public async Task<Result> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var u = await users.FindByEmailAsync(email.Trim());
        if (u is null) return Result.Fail("Ссылка сброса пароля недействительна или истекла");
        var result = await users.ResetPasswordAsync(u, token, newPassword);
        return result.Succeeded
            ? Result.Ok()
            : Result.Fail(string.Join("; ", result.Errors.Select(e => e.Description)));
    }

    private async Task<AuthTokens> CreateSession(AppUser user, string? ipAddress, string? userAgent,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        db.UserSessions.Add(new UserSession
        {
            UserId = user.Id, RefreshTokenHash = Hash(refresh), CreatedAtUtc = now, LastSeenAtUtc = now,
            ExpiresAtUtc = now.Add(RefreshLifetime), IpAddress = ipAddress, UserAgent = userAgent
        });
        await db.SaveChangesAsync(ct);
        return new AuthTokens(user.Id, await CreateAccessToken(user), refresh, now.AddMinutes(15));
    }

    private async Task<string> CreateAccessToken(AppUser user)
    {
        return tokenGenerator.Generate((await signIn.CreateUserPrincipalAsync(user)).Claims);
    }

    private async Task<UserProfileDto> Profile(AppUser user)
    {
        return new UserProfileDto(user.Id, user.Email ?? "", user.FullName.FirstName, user.FullName.LastName,
            user.Language,
            user.TimeZone, await users.GetRolesAsync(user), user.FirstLoginAtUtc, user.LastLoginAtUtc);
    }

    private static string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}