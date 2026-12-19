using GYMSystem_Part07.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
    }
}
