using Microsoft.EntityFrameworkCore.ChangeTracking;
using SenswiseCaseAPI.Domain.Entities.Common;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories.Common
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task<List<TEntity>> GetAll();
        Task<EntityEntry<TEntity>> AddAsync(TEntity entity);
        EntityEntry<TEntity> Update(TEntity entity);
        Task<EntityEntry<TEntity>> RemoveAsync(int id);
    }
}
