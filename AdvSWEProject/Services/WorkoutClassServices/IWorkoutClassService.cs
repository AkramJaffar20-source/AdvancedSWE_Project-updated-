using AdvSWEProject.DTOs.TrainerDTOs;
using AdvSWEProject.DTOs.WorkoutClassDTOs;

namespace AdvSWEProject.Services.WorkoutClassServices
{
    public interface IWorkoutClassService
    {
        Task<IEnumerable<WorkoutClassDto>> GetAllWorkoutClassesAsync();
        Task<IEnumerable<WorkoutClassDto>> GetWorkoutClassesByTrainer(Guid trainerId);
        Task<WorkoutClassDto?> GetWorkoutClassByIdAsync(Guid id);
        Task<WorkoutClassDto> AddWorkoutClassAsync(AddWorkoutClassDto addWorkoutClassDto);
        Task<bool> UpdateWorkoutClass(Guid id, UpdateWorkoutClassDto updateWorkoutClassDto);
        Task<bool> DeleteWorkoutClass(Guid id);

    }
}
