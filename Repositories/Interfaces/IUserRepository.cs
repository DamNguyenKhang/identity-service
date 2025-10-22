using identity_service.Entities;

namespace identity_service.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User, Guid>
    {
        Task<User> GetByUsername(string username);
    }
}
