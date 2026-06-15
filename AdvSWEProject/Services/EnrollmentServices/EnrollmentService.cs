using AdvSWEProject.Data;
using AdvSWEProject.DTOs.EnrollmentDTOs;
using AdvSWEProject.Repos.EnrollmentRepos;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Services.EnrollmentServices
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepo _repo;
        private readonly AppDbContext _context;
        public EnrollmentService(IEnrollmentRepo repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }
        public async Task<bool> DeleteEnrollmentAsync(Guid enrollmentId)
        {
            return await _repo.DeleteEnrollmentAsync(enrollmentId);
        }

        public async Task<EnrollmentDto> EnrollAsync(Guid memberId, Guid classId)
        {
            var memberExists = await _context.Members.AnyAsync(m => m.Id == memberId);
            if (!memberExists) throw new KeyNotFoundException("Member not found");
            var classExists = await _context.WorkoutClasses.AnyAsync(c => c.Id == classId);
            if (!classExists) throw new KeyNotFoundException("workout class not found");
            var result = await _repo.EnrollAsync(memberId, classId);
            return new EnrollmentDto
            { 
             Id=result.Id,
             EnrolledAt=result.EnrolledAt,
             Status=result.Status
            };
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentByClassAsync(Guid classId)
        {
            var result = await _repo.GetAllForSpecificClassAsync(classId);
            return result.Select(e => new EnrollmentDto
            { 
             Id=e.Id,
             EnrolledAt=e.EnrolledAt,
             Status=e.Status
            });
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentByMemberAsync(Guid memberId)
        {
            var result = await _repo.GetAllForSpecificMemberAsync(memberId);
            return result.Select(e => new EnrollmentDto { 
              Id=e.Id,
              EnrolledAt=e.EnrolledAt,
              Status=e.Status
            });
        }
    }
}
