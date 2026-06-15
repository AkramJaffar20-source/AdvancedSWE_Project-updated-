using AdvSWEProject.Models;

namespace AdvSWEProject.Repos.EnrollmentRepos
{
    public interface IEnrollmentRepo
    {
        Task<IEnumerable<Enrollment>> GetAllForSpecificMemberAsync(Guid memberId);
        Task<IEnumerable<Enrollment>> GetAllForSpecificClassAsync(Guid classId);
        Task<Enrollment> EnrollAsync(Guid memberId, Guid classId);
        Task<bool> DeleteEnrollmentAsync(Guid EnrollmentId);
        Task SaveChangesAsync();
    }
}
