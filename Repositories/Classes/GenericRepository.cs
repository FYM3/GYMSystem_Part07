using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class GenericRepository<IEntity> : IGenericRepository<IEntity> where IEntity : BaseEntity
    {
        private readonly GymDBContext gymDBContext;
        public GenericRepository(GymDBContext gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await gymDBContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<IEnumerable<IEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDBContext.Set<IEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<IEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymDBContext.Set<IEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAsync(IEntity entity, CancellationToken ct = default)
        {
            gymDBContext.Set<IEntity>().Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<IEntity, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Set<IEntity>().AnyAsync(exp, ct);
        }
        public async Task<IEntity?> GetFirstOrDefault(Expression<Func<IEntity, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Set<IEntity>().FirstOrDefaultAsync(exp, ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(IEntity entity, CancellationToken ct = default)
        {
            gymDBContext.Set<IEntity>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> CountAsync(Expression<Func<IEntity, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await gymDBContext.Set<IEntity>().CountAsync(ct)
                               : await gymDBContext.Set<IEntity>().CountAsync(exp, ct);
        }
    }

}
