using Core.Common.Errors;
using FluentResults;
using Microsoft.AspNetCore.Identity;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Application.User;

public class UserService(UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IUserRepository userRepository,
    IAccessTokenGenerator tokenGenerator) : IUserService
{
    public async Task<Result<LoginInfoDto>> RegisterAsync(FullName fullName, string email, string password)
    {
        var user = new AppUser { Email = email, FullName = fullName, UserName = email, };
        
        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return Result.Fail(AppError.Validation(
                string.Join(Environment.NewLine, result.Errors.Select(error => error.Description))));
        }

        await userRepository.UnitOfWork.SaveChangesAsync();
        
        return Result.Ok(new LoginInfoDto 
        {
            UserId = user.Id,
            AccessToken = await GenerateAccessToken(user)
        });


    }
    
    public async Task<Result<LoginInfoDto>> LoginAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null || !await userManager.CheckPasswordAsync(user, password))
            return Result.Fail(AppError.Unauthorized("Неверный email или password"));
        var accessToken = await GenerateAccessToken(user);
        await userManager.UpdateAsync(user);

        return Result.Ok(new LoginInfoDto
        {
            UserId = user.Id,
            AccessToken = accessToken
        });
    }
    
    private async Task<string> GenerateAccessToken(AppUser appUser)
    {
        var principal = await signInManager.CreateUserPrincipalAsync(appUser);
        
        return tokenGenerator.Generate(principal.Claims);
    }


}