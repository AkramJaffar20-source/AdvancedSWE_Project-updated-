using AdvSWEProject.Data;
using AdvSWEProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Repos.EnrollmentRepos
{
    public class EnrollmentRepo : IEnrollmentRepo
    {
        private readonly AppDbContext _context;
        public EnrollmentRepo(AppDbContext context)
        {
            _context = context;   
        }

        public async Task<bool> DeleteEnrollmentAsync(Guid EnrollmentId)
        {
            var enrollment = await _context.Enrollment.FindAsync(EnrollmentId);
            if (enrollment == null) return false;
            _context.Enrollment.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Enrollment> EnrollAsync(Guid memberId, Guid classId)
        {
            var exists = await _context.Enrollment.AnyAsync(e => e.MemberId == memberId && e.WorkoutClassId == classId);
            if(exists)
            {
                throw new InvalidOperationException("Member is already enrolled in this class.");
            }
            var enrollment = new Enrollment
            { 
              Id= Guid.NewGuid(),
              MemberId=memberId,
              WorkoutClassId=classId,
              EnrolledAt=DateTime.UtcNow
            };
            await _context.Enrollment.AddAsync(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetAllForSpecificClassAsync(Guid classId)
        {
            return await _context.Enrollment
                .Where(e => e.WorkoutClassId == classId)
                .Include(e => e.Member)
                .Include(e=>e.WorkoutClass)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enrollment>> GetAllForSpecificMemberAsync(Guid memberId)
        {
            return await _context.Enrollment
                .Where(e => e.MemberId == memberId)
                .Include(e => e.WorkoutClass)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
