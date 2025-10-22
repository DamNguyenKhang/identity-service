using identity_service.Entities;
using identity_service.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace identity_service.Repositories.Implements
{
    public class UserRepository : Repository<User, Guid>, IUserRepository
    {
        public UserRepository(AppDbContext context, ILogger<Repository<User, Guid>> logger) : base(context, logger)
        {
        }
        public async Task<User> GetByUsername(string username) => await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
    }
}
