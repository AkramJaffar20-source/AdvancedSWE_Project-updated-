using AdvSWEProject.DTOs.MemberDTOs;
using AdvSWEProject.DTOs.MembershipPlanDTOs;
using AdvSWEProject.Services.MembershipPlanServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AdvSWEProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MembershipPlansController : ControllerBase
    {
        private readonly IMembershipPlanService _membershipPlanService;
        public MembershipPlansController(IMembershipPlanService membershipPlanService)
        {
            _membershipPlanService = membershipPlanService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMembershipsAsync()
        {
            var memberships = await _membershipPlanService.GetAllMembershipPlansAsync();
            return Ok(memberships);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMembershipPlanById(Guid id)
        {
            var membership = await _membershipPlanService.GetMembershipPlanByIdAsync(id);
            if (membership == null) return NotFound();
            return Ok(membership);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddMembershipPlanAsync(AddMembershipPlanDto addMembershipPlanDto)
        {
            var membership = await _membershipPlanService.AddMembershipPlanAsync(addMembershipPlanDto);
            return CreatedAtAction(nameof(GetMembershipPlanById), new { id = membership.Id }, membership);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMembershipPlanAsync(Guid id,UpdateMembershipPlanDto updateMembershipPlanDto)
        {
            var result = await _membershipPlanService.UpdateMembershipPlan(id,updateMembershipPlanDto);
            if (!result) return NotFound();
            return Ok("membershp plan has been updated successfully");
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMembershipPlanAsync(Guid id)
        {
            var result = await _membershipPlanService.DeleteMembershipPlan(id);
            if (!result) return NotFound();
            return Ok("membership plan has been deleted successfully");
        }
    }
}
