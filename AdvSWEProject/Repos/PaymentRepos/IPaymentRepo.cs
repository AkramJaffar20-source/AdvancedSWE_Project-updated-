using AdvSWEProject.Models;

namespace AdvSWEProject.Repos.PaymentRepos
{
    public interface IPaymentRepo
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<IEnumerable<Payment>> GetAllForSpecificMemberAsync(Guid memberId);
        Task<Payment> AddPayment(Payment payment);
        Task<bool> DeleteAsync(Guid paymentId);
    }
}
