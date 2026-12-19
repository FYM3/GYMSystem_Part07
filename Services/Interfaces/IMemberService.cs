using GYMSystem_Part07.Entites;
using GYMSystem_Part07.ViewModels.Member;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> AddMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<EditMemberViewModel> GetMemberToUpdateAsync(int Id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int Id, EditMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int Id, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default);
    }
}
