using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.DTOs.MembershipPlanDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.GenericRepos;
using System.Reflection.Metadata.Ecma335;

namespace AdvSWEProject.Services.MembershipPlanServices
{
    public class MembershipPlanService:IMembershipPlanService
    {
        private readonly IGenericRepo<MembershipPlan> _repo;
        public MembershipPlanService(IGenericRepo<MembershipPlan> repo)
        {
            _repo = repo;
        }

        public async Task<membershipPlanDto> AddMembershipPlanAsync(AddMembershipPlanDto addMembershipPlanDto)
        {
            var membership = new MembershipPlan { 
             Id=Guid.NewGuid(),
             Name=addMembershipPlanDto.Name,
             Description=addMembershipPlanDto.Description,
             DurationInDays=addMembershipPlanDto.DurationInDays,
             IsActive=addMembershipPlanDto.IsActive,
             Price=addMembershipPlanDto.Price
            };
            await _repo.AddAsync(membership);
            await _repo.SaveChangesAsync();
            return new membershipPlanDto { 
             Id=membership.Id,
             Name=membership.Name,
             Description=membership.Description,
             DurationInDays=membership.DurationInDays,
             Price=membership.Price,
             IsActive=membership.IsActive
            };
        }

        public  async Task<bool> DeleteMembershipPlan(Guid id)
        {
            var membership = await _repo.GetByIdAsync(id);
            if (membership == null) return false;
             _repo.Delete(id);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<membershipPlanDto>> GetAllMembershipPlansAsync()
        {
            var memberships = await _repo.GetAllAsync();
            return memberships.Select(m => new membershipPlanDto {
              Id=m.Id,
              Name=m.Name,
              Description=m.Description,
              Price=m.Price,
              DurationInDays=m.DurationInDays,
              IsActive=m.IsActive
            });
        }

        public async Task<membershipPlanDto?> GetMembershipPlanByIdAsync(Guid id)
        {
            var membership = await _repo.GetByIdAsync(id);
            if (membership == null) return null;
            return new membershipPlanDto { 
                Id=membership.Id,
                Name=membership.Name,
                Description=membership.Description,
                Price=membership.Price,
                DurationInDays=membership.DurationInDays,
                IsActive=membership.IsActive
              };
        }

        public async Task<bool> UpdateMembershipPlan(Guid id, UpdateMembershipPlanDto updateMembershipPlanDto)
        {
            var membership = await _repo.GetByIdAsync(id);
            if (membership == null) return false;
            membership.Name = updateMembershipPlanDto.Name;
            membership.Description = updateMembershipPlanDto.Description;
            membership.DurationInDays = updateMembershipPlanDto.DurationInDays;
            membership.Price = updateMembershipPlanDto.Price;
            membership.IsActive = updateMembershipPlanDto.IsActive;
            _repo.Update(membership);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
