using GYMSystem_Part07.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>>? exp = null, CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
