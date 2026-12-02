using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Core.Common.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Application.User;

public class AccessTokenGenerator : IAccessTokenGenerator
{
    private readonly AuthOptions authOptions;
    
    public AccessTokenGenerator(AuthOptions authOptions)
    {
        this.authOptions = authOptions;
    }
    
    public string Generate(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authOptions.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var token = new JwtSecurityToken(
            issuer: authOptions.Issuer,
            audience: authOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}