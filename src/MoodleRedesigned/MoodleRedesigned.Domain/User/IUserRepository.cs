using MoodleRedesigned.Domain.Seed;

namespace MoodleRedesigned.Domain.User;

public interface IUserRepository
{
    public IUnitOfWork UnitOfWork { get; }
}