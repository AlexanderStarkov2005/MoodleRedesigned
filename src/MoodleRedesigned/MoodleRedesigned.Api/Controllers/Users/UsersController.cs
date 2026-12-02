using System.Security.Claims;
using Core.Common.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MoodleRedesigned.Api.Controllers.Users.Requests;
using MoodleRedesigned.Application.User;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Api.Controllers.Users;

[ApiController]
[Route("api/v1")]
public class UsersController(IUserService userService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
    private string? RefreshCookie => Request.Cookies["moodle_refresh"];
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();
    private string? Agent => Request.Headers.UserAgent.ToString();

    private void SetRefreshCookie(string token)
    {
        Response.Cookies.Append("moodle_refresh", token,
            new CookieOptions
            {
                HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(30), Path = "/api/v1/auth"
            });
    }

    private void ClearRefreshCookie()
    {
        Response.Cookies.Delete("moodle_refresh",
            new CookieOptions
                { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Path = "/api/v1/auth" });
    }

    private ActionResult<AuthTokens> ReturnTokens(AuthTokens tokens)
    {
        SetRefreshCookie(tokens.RefreshToken);
        return Ok(new { tokens.UserId, tokens.AccessToken, tokens.AccessTokenExpiresAtUtc });
    }

    [HttpPost("auth/register")]
    [ProducesResponseType(typeof(LoginInfoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginInfoDto>> Register([FromBody] RegisterByEmailRequest request)
    {
        return (await userService.RegisterAsync(
            new FullName { FirstName = request.FirstName, LastName = request.LastName },
            request.Email, request.Password)).ToActionResult();
    }

    [HttpPost("auth/login")]
    [EnableRateLimiting("auth")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokens>> Login([FromBody] LoginByEmailRequest request, CancellationToken ct)
    {
        var result = await userService.LoginAsync(request.Email, request.Password, Ip, Agent, ct);
        if (result.IsFailed) return result.ToActionResult();
        return ReturnTokens(result.Value);
    }

    [HttpPost("auth/guest")]
    [EnableRateLimiting("auth")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokens>> Guest(CancellationToken ct)
    {
        var result = await userService.CreateGuestSessionAsync(Ip, Agent, ct);
        if (result.IsFailed) return result.ToActionResult();
        return ReturnTokens(result.Value);
    }

    [HttpPost("auth/refresh")]
    [EnableRateLimiting("auth")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokens>> Refresh([FromBody] RefreshRequest? body, CancellationToken ct)
    {
        var result = await userService.RefreshAsync(body?.RefreshToken ?? RefreshCookie ?? "", Ip, Agent, ct);
        if (result.IsFailed)
        {
            ClearRefreshCookie();
            return result.ToActionResult();
        }

        return ReturnTokens(result.Value);
    }

    [HttpPost("auth/logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromQuery] Guid sessionId, CancellationToken ct)
    {
        var result = await userService.LogoutAsync(UserId, sessionId, ct);
        ClearRefreshCookie();
        return result.ToActionResult();
    }

    [HttpPost("auth/forgot-password")]
    [EnableRateLimiting("auth")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        await userService.RequestPasswordResetAsync(request.Email);
        return Accepted();
    }

    [HttpPost("auth/reset-password")]
    [EnableRateLimiting("auth")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        return (await userService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword))
            .ToActionResult();
    }

    [HttpPost("auth/qr")]
    [Authorize]
    public async Task<ActionResult<string>> CreateQr(CancellationToken ct)
    {
        var result = await userService.CreateQrTokenAsync(UserId, ct);
        return result.ToActionResult();
    }

    [HttpPost("auth/qr/exchange")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokens>> ExchangeQr([FromBody] QrExchangeRequest request, CancellationToken ct)
    {
        var result = await userService.ExchangeQrTokenAsync(request.Token, Ip, Agent, ct);
        if (result.IsFailed) return result.ToActionResult();
        return ReturnTokens(result.Value);
    }

    [HttpGet("auth/sessions")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyCollection<UserSessionDto>>> Sessions(CancellationToken ct)
    {
        return (await userService.GetSessionsAsync(UserId, RefreshCookie, ct)).ToActionResult();
    }

    [HttpDelete("auth/sessions/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> RevokeSession(Guid id, CancellationToken ct)
    {
        await userService.LogoutAsync(UserId, id, ct);
        return NoContent();
    }

    [HttpGet("users/me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> Profile()
    {
        return (await userService.GetProfileAsync(UserId)).ToActionResult();
    }

    [HttpPut("users/me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        return (await userService.UpdateProfileAsync(UserId, request.FirstName, request.LastName, request.Language,
            request.TimeZone)).ToActionResult();
    }
}