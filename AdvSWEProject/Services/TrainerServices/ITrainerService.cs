using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.DTOs.TrainerDTOs;

namespace AdvSWEProject.Services.TrainerServices
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerDto>> GetAllTrainersAsync();
        Task<TrainerDto?> GetTrainerByIdAsync(Guid id);
        Task<TrainerDto> AddTrainerAsync(AddTrainerDto trainerDto);
        Task<bool> UpdateTrainer(Guid id, UpdateTrainerDto updateTrainerDto);
        Task<bool> DeleteTrainer(Guid id);
    }
}
