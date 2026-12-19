using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDBContext gymDBContext;

        public MemberRepository(GymDBContext gymDBContext) : base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return gymDBContext.Members.AsNoTracking().Where(X => X.Id == memberId).Select(X => X.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
