namespace MoodleRedesigned.Api.Controllers.Users.Requests;

public sealed record RefreshRequest(string? RefreshToken);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);

public sealed record QrExchangeRequest(string Token);

public sealed record UpdateProfileRequest(string FirstName, string LastName, string Language, string TimeZone);