using AdvSWEProject.Data;
using AdvSWEProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Repos.PaymentRepos
{
    public class PaymentRepo : IPaymentRepo
    {
        private readonly AppDbContext _context;
        public PaymentRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Payment> AddPayment(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> DeleteAsync(Guid paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return false;
            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.MembershipPlan)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetAllForSpecificMemberAsync(Guid memberId)
        {
            return await _context.Payments
                .Where(p => p.MemberId == memberId)
                .Include(p => p.MembershipPlan)
                .ToListAsync();
        }
    }
}
