namespace MoodleRedesigned.Api.Controllers.Users.Requests;

public class RegisterByEmailRequest
{
    public required string Email { get; init; }
    public required string Password { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}