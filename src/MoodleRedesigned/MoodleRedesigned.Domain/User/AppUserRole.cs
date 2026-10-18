using Microsoft.AspNetCore.Identity;

namespace MoodleRedesigned.Domain.User;

public class AppUserRole : IdentityRole<Guid>
{
    internal AppUserRole()
    {
    }

    public AppUserRole(string roleName) : base(roleName)
    {
    }
}