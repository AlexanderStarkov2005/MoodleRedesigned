using System.Security.Claims;

namespace MoodleRedesigned.Application.User;

public interface IAccessTokenGenerator
{
    string Generate(IEnumerable<Claim> claims);
}