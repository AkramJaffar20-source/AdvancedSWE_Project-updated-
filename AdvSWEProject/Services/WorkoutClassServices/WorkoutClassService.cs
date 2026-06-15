using AdvSWEProject.Data;
using AdvSWEProject.DTOs.WorkoutClassDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.GenericRepos;
using AdvSWEProject.Repos.WorkoutClassReps;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Services.WorkoutClassServices
{
    public class WorkoutClassService : IWorkoutClassService
    {
        private readonly IGenericRepo<WorkoutClass> _repo;
        private readonly IWorkoutClassRepo _workoutClassRepo;
        private readonly AppDbContext _context;

        public WorkoutClassService(
            IGenericRepo<WorkoutClass> repo,
            IWorkoutClassRepo workoutClassRepo,
            AppDbContext context)
        {
            _repo = repo;
            _workoutClassRepo = workoutClassRepo;
            _context = context;
        }

        public async Task<WorkoutClassDto> AddWorkoutClassAsync(AddWorkoutClassDto addWorkoutClassDto)
        {
            var trainerExists = await _context.Trainers.AnyAsync(t => t.Id == addWorkoutClassDto.TrainerId);
            if (!trainerExists) throw new KeyNotFoundException("Trainer not found");

            var workoutClass = new WorkoutClass
            {
                Id = Guid.NewGuid(),
                Name = addWorkoutClassDto.Name,
                Description = addWorkoutClassDto.Description,
                DurationInMinutes = addWorkoutClassDto.DurationInMinutes,
                IsActive = addWorkoutClassDto.IsActive,
                ScheduledAt = addWorkoutClassDto.ScheduledAt,
                TrainerId = addWorkoutClassDto.TrainerId
            };

            await _repo.AddAsync(workoutClass);
            await _repo.SaveChangesAsync();

            return new WorkoutClassDto
            {
                Id = workoutClass.Id,
                Name = workoutClass.Name,
                Description = workoutClass.Description,
                DurationInMinutes = workoutClass.DurationInMinutes,
                IsActive = workoutClass.IsActive,
                ScheduledAt = workoutClass.ScheduledAt,
                TrainerId = workoutClass.TrainerId
            };
        }

        public async Task<bool> DeleteWorkoutClass(Guid id)
        {
            var workoutClass = await _repo.GetByIdAsync(id);
            if (workoutClass == null) return false;
            _repo.Delete(id);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<WorkoutClassDto>> GetAllWorkoutClassesAsync()
        {
            var workoutClasses = await _repo.GetAllAsync();
            return workoutClasses.Select(s =>
                new WorkoutClassDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    DurationInMinutes = s.DurationInMinutes,
                    IsActive = s.IsActive,
                    ScheduledAt = s.ScheduledAt,
                    TrainerId = s.TrainerId,
                });
        }

        public async Task<WorkoutClassDto?> GetWorkoutClassByIdAsync(Guid id)
        {
            var workoutClass = await _repo.GetByIdAsync(id, w => w.Trainer!);
            if (workoutClass == null) return null;

            return new WorkoutClassDto
            {
                Id = workoutClass.Id,
                Name = workoutClass.Name,
                Description = workoutClass.Description,
                DurationInMinutes = workoutClass.DurationInMinutes,
                IsActive = workoutClass.IsActive,
                ScheduledAt = workoutClass.ScheduledAt,
                TrainerId = workoutClass.TrainerId,
                TrainerName = workoutClass.Trainer?.FullName
            };
        }

        public async Task<IEnumerable<WorkoutClassDto>> GetWorkoutClassesByTrainer(Guid trainerId)
        {
            var workoutClasses = await _workoutClassRepo.GetByTrainerAsync(trainerId);
            return workoutClasses.Select(s =>
                new WorkoutClassDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    DurationInMinutes = s.DurationInMinutes,
                    IsActive = s.IsActive,
                    ScheduledAt = s.ScheduledAt,
                    TrainerId = s.TrainerId,
                    TrainerName = s.Trainer?.FullName
                });
        }

        public async Task<bool> UpdateWorkoutClass(Guid id, UpdateWorkoutClassDto updateWorkoutClassDto)
        {
            var workoutClass = await _repo.GetByIdAsync(id);
            if (workoutClass == null) return false;

            var trainerExists = await _context.Trainers.AnyAsync(t => t.Id == updateWorkoutClassDto.TrainerId);
            if (!trainerExists) throw new KeyNotFoundException("Trainer not found");

            workoutClass.Name = updateWorkoutClassDto.Name;
            workoutClass.Description = updateWorkoutClassDto.Description;
            workoutClass.DurationInMinutes = updateWorkoutClassDto.DurationInMinutes;
            workoutClass.ScheduledAt = updateWorkoutClassDto.ScheduledAt;
            workoutClass.IsActive = updateWorkoutClassDto.IsActive;
            workoutClass.TrainerId = updateWorkoutClassDto.TrainerId;

            _repo.Update(workoutClass);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
