using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.DTOs.TrainerDTOs;
using AdvSWEProject.Services.TrainerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AdvSWEProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TrainersController : ControllerBase
    {
        private readonly ITrainerService _trainerService;
        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllTrainers()
        {
            var trainers = await _trainerService.GetAllTrainersAsync();
            return Ok(trainers);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainerById(Guid id)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null) return NotFound();
            return Ok(trainer);
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AddTrainer(AddTrainerDto addTrainerDto)
        {
            var trainer = await _trainerService.AddTrainerAsync(addTrainerDto);
            return CreatedAtAction(nameof(GetTrainerById), new { id = trainer.Id }, trainer);
        }
        [HttpPut("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> UpdateTrainer(Guid id,UpdateTrainerDto updateTrainerDto)
        {
            var result=await _trainerService.UpdateTrainer(id,updateTrainerDto);
            if (!result) return NotFound();
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> DeleteTrainer(Guid id)
        {
            var result = await _trainerService.DeleteTrainer(id);
            if (!result) return NotFound();
            return NoContent();
        }

    }
}
