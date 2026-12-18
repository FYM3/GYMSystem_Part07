using GYMSystem_Part07.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Interfaces
{
    public interface IMemberShipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAdnPlanAsync(Expression<Func<MemberShip, bool>>? exp = default, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default);
    }
}
