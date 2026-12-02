using Microsoft.AspNetCore.Identity;

namespace MoodleRedesigned.Domain.User;

public class AppUser : IdentityUser<Guid>
{
    public FullName FullName { get; set; } = new();
    public string Language { get; set; } = "ru";
    public string TimeZone { get; set; } = "UTC";
    public DateTime? FirstLoginAtUtc { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }

}