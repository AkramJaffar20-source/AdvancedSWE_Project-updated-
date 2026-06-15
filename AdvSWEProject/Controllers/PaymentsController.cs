using AdvSWEProject.DTOs.PaymentDTOs;
using AdvSWEProject.Services.PaymentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdvSWEProject.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var result = await _service.GetAllPaymentsAsync();
            return Ok(result);
        }

        [HttpGet("member/{memberId:guid}")]
        public async Task<IActionResult> GetByMember(Guid memberId)
        {
            var result = await _service.GetpaymentsBySpecificMemberAsync(memberId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddPayment(AddPaymentDto addPaymentDto)
        {
            try
            {
                var result = await _service.AddPayment(addPaymentDto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{paymentId:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePaymentRecord(Guid paymentId)
        {
            var result = await _service.DeletePaymentAsync(paymentId);
            if (!result) return NotFound();
            return Ok("payment has been deleted successfully");
        }
    }
}
