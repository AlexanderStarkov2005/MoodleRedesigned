using Core.Common.Errors;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MoodleRedesigned.Api.Controllers.Users.Requests;
using MoodleRedesigned.Application.User;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Api.Controllers.Users;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginInfoDto>> Register([FromBody] RegisterByEmailRequest request)
    {
        var result = await userService.RegisterAsync(
            new FullName { FirstName = request.FirstName, LastName = request.LastName, },
            request.Email,
            request.Password);
        return result.ToActionResult();
    }
    
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginInfoDto>> Login([FromBody] LoginByEmailRequest request)
    {
        var result = await userService.LoginAsync(request.Email, request.Password);
        return result.ToActionResult();
    }
}