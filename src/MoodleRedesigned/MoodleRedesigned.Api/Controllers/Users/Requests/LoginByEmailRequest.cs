namespace MoodleRedesigned.Api.Controllers.Users.Requests;

public class LoginByEmailRequest
{
    public required string Email { get; init; }
    public required string Password { get; set; }
}