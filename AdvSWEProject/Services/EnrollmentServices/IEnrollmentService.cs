using AdvSWEProject.DTOs.EnrollmentDTOs;

namespace AdvSWEProject.Services.EnrollmentServices
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollAsync(Guid memberId, Guid classId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentByMemberAsync(Guid memberId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentByClassAsync(Guid classId);
        Task<bool> DeleteEnrollmentAsync(Guid enrollmentId);
    }
}
