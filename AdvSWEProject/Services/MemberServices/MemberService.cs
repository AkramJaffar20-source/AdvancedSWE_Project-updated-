using AdvSWEProject.Data;
using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.GenericRepos;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Services.MemberServices
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepo<Member> _repo;
        private readonly AppDbContext _context;

        public MemberService(IGenericRepo<Member> repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<MemberDto> AddMemberAsync(AddMemberDto memberDto)
        {
            var planExists = await _context.MembershipPlans.AnyAsync(p => p.Id == memberDto.MembershipPlanId);
            if (!planExists) throw new KeyNotFoundException("Membership plan not found");

            var member = new Member
            {
                Id = Guid.NewGuid(),
                FullName = memberDto.FullName,
                Email = memberDto.Email,
                PhoneNumber = memberDto.PhoneNumber,
                Address = memberDto.Address,
                JoinDate = memberDto.JoinDate,
                IsActive = memberDto.IsActive,
                MembershipPlanId = memberDto.MembershipPlanId
            };

            await _repo.AddAsync(member);
            await _repo.SaveChangesAsync();

            return new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                PhoneNumber = member.PhoneNumber,
                Email = member.Email,
                Address = member.Address,
                JoinDate = member.JoinDate,
                IsActive = member.IsActive,
                MembershipPlanId = member.MembershipPlanId,
                MembershipPlanName = member.MembershipPlan?.Name
            };
        }

        public async Task<bool> DeleteMember(Guid id)
        {
            var member = await _repo.GetByIdAsync(id);
            if (member == null) return false;
            _repo.Delete(id);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            var members = await _repo.GetAllAsync(m => m.MembershipPlan!);
            return members.Select(m => new MemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                Address = m.Address,
                JoinDate = m.JoinDate,
                IsActive = m.IsActive,
                MembershipPlanId = m.MembershipPlanId,
                MembershipPlanName = m.MembershipPlan?.Name
            });
        }

        public async Task<MemberDto?> GetMemberByIdAsync(Guid id)
        {
            var member = await _repo.GetByIdAsync(id, m => m.MembershipPlan!);
            if (member == null) return null;

            return new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                JoinDate = member.JoinDate,
                IsActive = member.IsActive,
                MembershipPlanId = member.MembershipPlanId,
                MembershipPlanName = member.MembershipPlan?.Name
            };
        }

        public async Task<bool> UpdateMember(Guid id, UpdateMemberDto memberDto)
        {
            var member = await _repo.GetByIdAsync(id);
            if (member == null) return false;

            var planExists = await _context.MembershipPlans.AnyAsync(p => p.Id == memberDto.MembershipPlanId);
            if (!planExists) throw new KeyNotFoundException("Membership plan not found");

            member.FullName = memberDto.FullName;
            member.Email = memberDto.Email;
            member.PhoneNumber = memberDto.PhoneNumber;
            member.Address = memberDto.Address;
            member.JoinDate = memberDto.JoinDate;
            member.IsActive = memberDto.IsActive;
            member.MembershipPlanId = memberDto.MembershipPlanId;

            _repo.Update(member);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
