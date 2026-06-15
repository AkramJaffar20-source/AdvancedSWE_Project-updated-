using AdvSWEProject.DTOs.WorkoutClassDTOs;
using AdvSWEProject.Models;

namespace AdvSWEProject.Repos.WorkoutClassReps
{
    public interface IWorkoutClassRepo
    {
        Task<IEnumerable<WorkoutClass>> GetByTrainerAsync(Guid trainerId);
    }
}
