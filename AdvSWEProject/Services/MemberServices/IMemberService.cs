using AdvSWEProject.DTOs.MemberDTOs;

namespace AdvSWEProject.Services.MemberServices
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();
        Task<MemberDto?> GetMemberByIdAsync(Guid id);
        Task<MemberDto> AddMemberAsync(AddMemberDto memberDto);
        Task<bool> UpdateMember(Guid id,UpdateMemberDto memberDto);
        Task<bool> DeleteMember(Guid id);
    }
}
