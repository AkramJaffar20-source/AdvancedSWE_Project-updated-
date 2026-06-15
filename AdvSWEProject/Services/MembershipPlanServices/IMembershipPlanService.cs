using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.DTOs.MembershipPlanDTOs;

namespace AdvSWEProject.Services.MembershipPlanServices
{
    public interface IMembershipPlanService
    {
        Task<IEnumerable<membershipPlanDto>> GetAllMembershipPlansAsync();
        Task<membershipPlanDto?> GetMembershipPlanByIdAsync(Guid id);
        Task<membershipPlanDto> AddMembershipPlanAsync(AddMembershipPlanDto addMembershipPlanDto);
        Task<bool> UpdateMembershipPlan(Guid id, UpdateMembershipPlanDto updateMembershipPlanDto);
        Task<bool> DeleteMembershipPlan(Guid id);

    }
}
