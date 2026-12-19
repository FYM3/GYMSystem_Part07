using GYMSystem_Part07.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Interfaces
{
    public interface IGenericRepository<IEntity> where IEntity : BaseEntity
    {
        Task<IEnumerable<IEntity>> GetAllAsync(CancellationToken ct = default);

        Task<IEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> AddAsync(IEntity entity, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(IEntity entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<IEntity, bool>> exp, CancellationToken ct = default);

        Task<IEntity?> GetFirstOrDefault(Expression<Func<IEntity, bool>> expression, CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<IEntity, bool>>? exp, CancellationToken ct = default);
    }
}
