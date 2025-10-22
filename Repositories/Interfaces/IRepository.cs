using Azure;
using System.Linq.Expressions;
using identity_service.Entities;

namespace identity_service.Repositories.Interfaces
{
    public interface IRepository<T, TID> where T : Entity<TID>
    {
        Task<IEnumerable<T>> GetAllAsync(
            params Expression<Func<T, object>>[] includes
        );
        Task<T> GetByIdAsync(TID id, params Expression<Func<T, object>>[] includes);
        Task AddAsync(T t);
        Task AddRangeAsync(IEnumerable<T> items);
        Task UpdateAsync(T t);
        Task RemoveAsync(T entity);

        Task<List<T>> GetAllByIdAsync(IEnumerable<TID> ids, params Expression<Func<T, object>>[] includes);

        Task SaveAsync();

    }
}
