using Microsoft.EntityFrameworkCore.ChangeTracking;
using SenswiseCaseAPI.Domain.Entities.Common;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories.Interface
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task<EntityEntry<TEntity>> AddAsync(TEntity entity);
        Task<List<TEntity>> GetAllAsync();
        EntityEntry<TEntity> Update(TEntity entity);
        Task<EntityEntry<TEntity>> RemoveAsync(int id);
    }
}
