using Azure;
using identity_service.Entities;
using System.Linq.Expressions;
using System.Security.Cryptography;
using identity_service.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace identity_service.Repositories.Implements
{
    public class Repository<T, TID>(AppDbContext context, ILogger<Repository<T, TID>> logger) : IRepository<T, TID> where T : Entity<TID>
    {
        protected readonly DbSet<T> _dbSet = context.Set<T>();
        

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task SaveAsync() => await context.SaveChangesAsync();

        public async Task AddRangeAsync(IEnumerable<T> items)
        {
            await _dbSet.AddRangeAsync(items);
            await context.SaveChangesAsync();
        }

        public async Task RemoveAsync(T entity)
        {
            _dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(
            params Expression<Func<T, object>>[] includes
        )
        {
            IQueryable<T> query = _dbSet;

            // Include navigation property nếu có
            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.ToListAsync();
        }


        public async Task<T> GetByIdAsync(TID id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            var entity = await query.SingleOrDefaultAsync(e => e.Id.Equals(id));

            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy {typeof(T).Name} với ID = {id}");

            return entity;
        }

        public async Task<List<T>> GetAllByIdAsync(IEnumerable<TID> ids, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            // Chỉ hỗ trợ property tên "Id"
            query = query.Where(e => ids.Contains(EF.Property<TID>(e, "Id")));
            return await query.ToListAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await context.SaveChangesAsync();
        }

    }
}
