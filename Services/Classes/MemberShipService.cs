using AutoMapper;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.MemberShip;
using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GYMSystem_Part07.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMapper mapper;
        public IGenericRepository<Member> memberrepo;
        private readonly IPlanRepository planrepo;
        private readonly IMemberShipRepository memberShip;

        public MemberShipService(IMemberShipRepository memberShip,
                                 IGenericRepository<Member> memberrepo,
                                 IPlanRepository planrepo, IMapper mapper)
        {
            this.memberShip = memberShip;
            this.memberrepo = memberrepo;
            this.planrepo = planrepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await memberShip.GetAllMembershipsWithMemberAdnPlanAsync(ct: ct);

            var membershipVM = mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);

            return membershipVM;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
            var member = await memberrepo.GetAllAsync(ct);

            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(member);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default)
        {
            var plan = await planrepo.GetAllPlansAsync(P => P.IsActive == true , ct);

            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plan);
        }

        public async Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (model is null)
                return false;

            if (!await memberrepo.AnyAsync(x => x.Id == model.MemberId, ct))
                return false;

            var plan = await planrepo.GetPlanByIdAsync(model.PlanId, ct);

            if (plan == null || !plan.IsActive)
                return false;

            var startDate = model.StartDate == default ? DateTime.Today : model.StartDate.Date;

            if (startDate < DateTime.Today)
                return false;

            var latestEndDate = await memberShip.GetLatestEndDateAsync(model.MemberId, DateTime.Today, ct);

            if (latestEndDate.HasValue && startDate < latestEndDate.Value.Date)
                startDate = latestEndDate.Value.Date;

            var membership = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await memberShip.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default)
        {
            var member = await memberShip.GetFirstOrDefault(X => X.Id == membershipId && X.EndDate > DateTime.Now, ct);

            if (member is null) return false;

            if (member.StartDate > DateTime.Now)
                return await memberShip.DeleteAsync(member ,ct) > 0;
            else
            {
                member.EndDate = DateTime.Now;
                member.UpdatedAt = DateTime.Now;

                return await memberShip.UpdateAsync(ct) > 0;
            }
        }
    }
}
