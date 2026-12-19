using GYMSystem_Part07.ViewModels.MemberShip;

namespace GYMSystem_Part07.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default);
    }
}
