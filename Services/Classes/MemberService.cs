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
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<MemberShip> memberShipRepository;
        private readonly IMapper _mapper;

        public MemberService(IGenericRepository<Member> memberRepository, IGenericRepository<MemberShip> memberShipRepository, IMapper mapper)
        {
            this._memberRepository = memberRepository;
            this.memberShipRepository = memberShipRepository;
            this._mapper = mapper;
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

            var MemberVM = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

            return MemberVM;
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            return await _memberRepository.AddAsync(member, ct) > 0;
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

            var Flag = await memberShipRepository.AnyAsync(exp => exp.MemberId == Id && exp.EndDate > DateTime.Now, ct);

            if (Flag)
                return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
