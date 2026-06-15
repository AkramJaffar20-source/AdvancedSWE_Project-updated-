using AdvSWEProject.DTOs.PaymentDTOs;

namespace AdvSWEProject.Services.PaymentServices
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<IEnumerable<PaymentDto>> GetpaymentsBySpecificMemberAsync(Guid memberId);
        Task<PaymentDto> AddPayment(AddPaymentDto addPaymentDto);
        Task<bool> DeletePaymentAsync(Guid paymentId);

    }
}
