using AdvSWEProject.DTOs.EnrollmentDTOs;
using AdvSWEProject.Services.EnrollmentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdvSWEProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        public EnrollmentsController(IEnrollmentService service)
        {
            _service = service;
        }

        [HttpGet("member/{memberId:guid}")]
        public async Task<IActionResult> GetByMember(Guid memberId)
        {
            var result = await _service.GetEnrollmentByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("class/{classId:guid}")]
        public async Task<IActionResult> GetByClass(Guid classId)
        {
            var result = await _service.GetEnrollmentByClassAsync(classId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Enroll([FromBody] AddEnrollmentDto addEnrollmentDto)
        {
            try
            {
                var result = await _service.EnrollAsync(addEnrollmentDto.MemberId, addEnrollmentDto.ClassId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEnrollment(Guid id)
        {
            var deleted = await _service.DeleteEnrollmentAsync(id);
            if (!deleted) return NotFound();
            return Ok("enrollment has been deleted successfully");
        }
    }
}
