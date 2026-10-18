using FluentResults;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Application.User;

public interface IUserService
{
    Task<Result<LoginInfoDto>> RegisterAsync(FullName fullName, string email, string password);
    
    Task<Result<LoginInfoDto>> LoginAsync(string email, string password);
}