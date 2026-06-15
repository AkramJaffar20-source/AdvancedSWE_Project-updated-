using AdvSWEProject.DTOs.WorkoutClassDTOs;
using AdvSWEProject.Services.WorkoutClassServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdvSWEProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutClassesController : ControllerBase
    {
        private readonly IWorkoutClassService _workoutClassService;

        public WorkoutClassesController(IWorkoutClassService workoutClassService)
        {
            _workoutClassService = workoutClassService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWorkoutClassesAsync()
        {
            var workoutClasses = await _workoutClassService.GetAllWorkoutClassesAsync();
            return Ok(workoutClasses);
        }

        [HttpGet("trainer/{trainerId:guid}")]
        public async Task<IActionResult> GetWorkoutClassesByTrainerAsync(Guid trainerId)
        {
            var workoutClasses = await _workoutClassService.GetWorkoutClassesByTrainer(trainerId);
            if (!workoutClasses.Any()) return NotFound();
            return Ok(workoutClasses);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetWorkoutClassByIdAsync(Guid id)
        {
            var workoutClass = await _workoutClassService.GetWorkoutClassByIdAsync(id);
            if (workoutClass == null) return NotFound();
            return Ok(workoutClass);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddWorkoutClassAsync(AddWorkoutClassDto addWorkoutClassDto)
        {
            try
            {
                var workoutClass = await _workoutClassService.AddWorkoutClassAsync(addWorkoutClassDto);
                return CreatedAtAction(nameof(GetWorkoutClassByIdAsync), new { id = workoutClass.Id }, workoutClass);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateWorkoutClassAsync(Guid id, UpdateWorkoutClassDto updateWorkoutClassDto)
        {
            try
            {
                var result = await _workoutClassService.UpdateWorkoutClass(id, updateWorkoutClassDto);
                if (!result) return NotFound();
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteWorkoutClassAsync(Guid id)
        {
            var result = await _workoutClassService.DeleteWorkoutClass(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
