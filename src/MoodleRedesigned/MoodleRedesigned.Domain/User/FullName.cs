using Microsoft.EntityFrameworkCore;

namespace MoodleRedesigned.Domain.User;

[Owned]
public class FullName
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}