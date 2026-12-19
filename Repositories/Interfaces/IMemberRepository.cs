using GYMSystem_Part07.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
