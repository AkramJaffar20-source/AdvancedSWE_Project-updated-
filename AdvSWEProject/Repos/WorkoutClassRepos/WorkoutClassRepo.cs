using AdvSWEProject.Data;
using AdvSWEProject.DTOs.WorkoutClassDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.GenericRepos;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Repos.WorkoutClassReps
{
    public class WorkoutClassRepo:GenericRepo<WorkoutClass>,IWorkoutClassRepo
    {
        public WorkoutClassRepo(AppDbContext context):base(context)
        {
        }

        public async Task<IEnumerable<WorkoutClass>> GetByTrainerAsync(Guid trainerId)
        {
            return await _context.WorkoutClasses
                .Where(x => x.TrainerId == trainerId)
                .Include(x => x.Trainer)
                .ToListAsync();
        }
    }
}
