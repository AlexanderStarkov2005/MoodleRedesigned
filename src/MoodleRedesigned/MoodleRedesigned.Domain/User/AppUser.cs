using Microsoft.AspNetCore.Identity;

namespace MoodleRedesigned.Domain.User;

public class AppUser : IdentityUser<Guid>
{
    public FullName FullName { get; set; }

}