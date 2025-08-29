using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SenswiseCaseAPI.Domain.Entities.Common;
using SenswiseCaseAPI.Exceptions;
using SenswiseCaseAPI.Infrastructure.Database.Context;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories.Common
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly UserDbContext _context;

        public Repository(UserDbContext context)
        {
            _context = context;
        }

        private DbSet<TEntity> Table => _context.Set<TEntity>();

        public async Task<List<TEntity>> GetAll() => await Table.ToListAsync();
        public async Task<EntityEntry<TEntity>> AddAsync(TEntity entity) => await Table.AddAsync(entity);

        public async Task<EntityEntry<TEntity>> RemoveAsync(int id)
        {
            var user = await Table.FindAsync(id);
            if (user is null) throw new UserNotFoundException();
            var result = Table.Remove(user);
            return result;
        }
        public EntityEntry<TEntity> Update(TEntity entity) => Table.Update(entity);
    }
}
