using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDBContext gymDBContext;

        public SessionRepository(GymDBContext gymDBContext) : base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

    }
}
