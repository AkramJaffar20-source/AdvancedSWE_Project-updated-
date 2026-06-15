using AdvSWEProject.DTOs.TrainerDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.GenericRepos;

namespace AdvSWEProject.Services.TrainerServices
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepo<Trainer> _repo;
        public TrainerService(IGenericRepo<Trainer> repo)
        {
            _repo =  repo;
        }
        public async Task<TrainerDto> AddTrainerAsync(AddTrainerDto trainerDto)
        {
            var trainer = new Trainer {
             Id=Guid.NewGuid(),
             FullName=trainerDto.FullName,
             Email=trainerDto.Email,
             Phone=trainerDto.Phone,
             Speciality=trainerDto.Speciality,
             Bio=trainerDto.Bio,
             HireDate=trainerDto.HireDate,
             IsActive=trainerDto.IsActive
            };

            await _repo.AddAsync(trainer);
            await _repo.SaveChangesAsync();

            return new TrainerDto { 
                Id=trainer.Id,
                FullName=trainer.FullName,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Speciality = trainer.Speciality,
                Bio = trainer.Bio,
                HireDate = trainer.HireDate,
                IsActive = trainer.IsActive
            };
        }

        public async Task<bool> DeleteTrainer(Guid id)
        {
            var trainer = await _repo.GetByIdAsync(id);
            if (trainer == null) return false;
            _repo.Delete(id);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TrainerDto>> GetAllTrainersAsync()
        {
            var trainers = await _repo.GetAllAsync();
            return trainers.Select(s => 
            new TrainerDto { 
               Id=s.Id,
               FullName=s.FullName,
               Email=s.Email,
               Phone=s.Phone,
               Speciality=s.Speciality,
               Bio=s.Bio,
               HireDate=s.HireDate,
               IsActive=s.IsActive
            });
        }

        public async Task<TrainerDto?> GetTrainerByIdAsync(Guid id)
        {
            var trainer = await _repo.GetByIdAsync(id);
            if (trainer == null) return null;

            return new TrainerDto {
                Id = trainer.Id,
                FullName = trainer.FullName,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Speciality = trainer.Speciality,
                Bio = trainer.Bio,
                HireDate = trainer.HireDate,
                IsActive = trainer.IsActive
            };
        }

        public async Task<bool> UpdateTrainer(Guid id, UpdateTrainerDto updateTrainerDto)
        {
            var trainer = await _repo.GetByIdAsync(id);
            if (trainer == null) return false;

            trainer.FullName = updateTrainerDto.FullName;
            trainer.Email = updateTrainerDto.Email;
            trainer.HireDate = updateTrainerDto.HireDate;
            trainer.Bio = updateTrainerDto.Bio;
            trainer.Phone = updateTrainerDto.Phone;
            trainer.IsActive = updateTrainerDto.IsActive;
            trainer.Speciality = updateTrainerDto.Speciality;

             _repo.Update(trainer);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
