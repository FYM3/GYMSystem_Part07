using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDBContext gymDBContext;

        public SessionRepository(GymDBContext gymDBContext) : base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await gymDBContext.Sessions.AsNoTracking().Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
