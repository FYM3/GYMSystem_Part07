using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDBContext context;
        public MemberShipRepository(GymDBContext dBContext) : base(dBContext)
        {
            this.context = dBContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAdnPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp is null ?
                await context.MemberShips.Include(x => x.Member).Include(x => x.Plan).AsNoTracking().ToListAsync(ct) :
                await context.MemberShips.Include(x => x.Member).Include(x => x.Plan).Where(exp).AsNoTracking().ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await context.MemberShips.Where(X => X.MemberId == memberId && X.EndDate > dateTime).MaxAsync(X => (DateTime?) X.EndDate , ct);
        }
    }
}
