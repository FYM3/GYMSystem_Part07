using AutoMapper;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Classes;
using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Net.WebSockets;

namespace GYMSystem_Part07.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IGenericRepository<MemberShip> memberShipRepository;
        private readonly IGenericRepository<Plan> planRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService attachmentService;

        public MemberService(IMemberRepository memberRepository,
                             IGenericRepository<MemberShip> memberShipRepository,
                             IGenericRepository<Plan> planRepository,
                             IMapper mapper,
                             IAttachmentService attachmentService)
        {
            this._memberRepository = memberRepository;
            this.memberShipRepository = memberShipRepository;
            this.planRepository = planRepository;
            this._mapper = mapper;
            this.attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var MemberVM = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return MemberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);

            if (member == null)
                return null;

            var memberships = await memberShipRepository.GetAllAsync(ct);
            var latestMembership = memberships
                .Where(ms => ms.MemberId == id)
                .OrderByDescending(ms => ms.EndDate)
                .ThenByDescending(ms => ms.Id)
                .FirstOrDefault();

            var now = DateTime.Now;
            string? status = null;
            string? planName = null;

            if (latestMembership is not null)
            {
                if (latestMembership.StartDate > now)
                    status = "Upcoming";
                else if (latestMembership.EndDate >= now)
                    status = "Active";
                else
                    status = "Expired";

                var plan = await planRepository.GetByIdAsync(latestMembership.PlanId, ct);
                planName = plan?.Name;
            }

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = planName,
                MembershipStatus = status,
                MembershipStartDate = latestMembership?.StartDate.ToString("yyyy-MM-dd"),
                MembershipEndDate = latestMembership?.EndDate.ToString("yyyy-MM-dd")
            };
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email || m.Phone == model.Phone, ct))
                return false;

            string? photo = null;
            if (model.PhotoFile is { Length: > 0 })
            {
                await using var stream = model.PhotoFile.OpenReadStream();
                photo = await attachmentService.UplodaAsync(stream, model.PhotoFile.FileName, "MembersPhoto");
            }

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result && !string.IsNullOrWhiteSpace(photo))
                attachmentService.Delete(photo, "MembersPhoto");

            return result;
        }

        public async Task<EditMemberViewModel> GetMemberToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(exp => exp.Id == Id, ct);

            if (member == null)
                return null!;

            var memberVM = _mapper.Map<EditMemberViewModel>(member);

            return memberVM;
        }

        public async Task<bool> UpdateMemberAsync(int Id, EditMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(exp => exp.Id == Id, ct);

            if (member == null)
                return false;

            var isEmailPhoneTaken = await _memberRepository.AnyAsync(m => (m.Email == model.Email && m.Phone == model.Phone) && m.Id != Id, ct);

            if (isEmailPhoneTaken)
                return false;

            _mapper.Map(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int Id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(exp => exp.Id == Id, ct);
            if (member == null)
                return false;

            var now = DateTime.Now;
            var hasActiveMembership = await memberShipRepository.AnyAsync(
                exp => exp.MemberId == Id && exp.StartDate <= now && exp.EndDate > now, ct);

            if (hasActiveMembership)
                return false;

            var memberships = await memberShipRepository.GetAllAsync(ct);
            var memberShipsToDelete = memberships.Where(m => m.MemberId == Id).ToList();

            foreach (var ship in memberShipsToDelete)
                await memberShipRepository.DeleteAsync(ship, ct);

            var photo = member.Photo;
            var deleted = await _memberRepository.DeleteAsync(member, ct) > 0;

            if (deleted && !string.IsNullOrWhiteSpace(photo))
                attachmentService.Delete(photo, "MembersPhoto");

            return deleted;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(id, ct);
        }
    }
}
