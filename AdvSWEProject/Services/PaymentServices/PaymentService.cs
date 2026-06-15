using AdvSWEProject.Data;
using AdvSWEProject.DTOs.PaymentDTOs;
using AdvSWEProject.Models;
using AdvSWEProject.Repos.PaymentRepos;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Services.PaymentServices
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepo _repo;
        private readonly AppDbContext _context;
        public PaymentService(IPaymentRepo repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }
        public async Task<PaymentDto> AddPayment(AddPaymentDto addPaymentDto)
        {
            var memberExists = await _context.Members.AnyAsync(m => m.Id == addPaymentDto.MemberId);
            if (!memberExists) throw new KeyNotFoundException("member is not found");
            var planExists = await _context.MembershipPlans.AnyAsync(p => p.Id == addPaymentDto.MembershipPlanId);
            if (!planExists) throw new KeyNotFoundException("membership plan is not found");
            var payment = new Payment
            {
                Id=Guid.NewGuid(),
                Amount = addPaymentDto.Amount,
                PaidAt = addPaymentDto.PaidAt == default ? DateTime.UtcNow : addPaymentDto.PaidAt,
                PaymentMethod = addPaymentDto.PaymentMethod,
                Status = addPaymentDto.Status,
                MemberId = addPaymentDto.MemberId,
                MembershipPlanId = addPaymentDto.MembershipPlanId
            };
            var result = await _repo.AddPayment(payment);
            return new PaymentDto {
                Id = result.Id,
                Amount = result.Amount,
                PaidAt = result.PaidAt,
                PaymentMethod = result.PaymentMethod,
                Status = result.Status,
                MemberId = result.MemberId,
                MembershipPlanId = result.MembershipPlanId
            };
        }

        public async Task<bool> DeletePaymentAsync(Guid paymentId)
        {
            return await _repo.DeleteAsync(paymentId);
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _repo.GetAllAsync();
            return payments.Select(p=> new PaymentDto {
              Id=p.Id,
              Amount=p.Amount,
              PaidAt=p.PaidAt,
             PaymentMethod=p.PaymentMethod,
             Status=p.Status,
             MemberId=p.MemberId,
             MembershipPlanId=p.MembershipPlanId
            });
        }

        public async Task<IEnumerable<PaymentDto>> GetpaymentsBySpecificMemberAsync(Guid memberId)
        {
            var payments = await _repo.GetAllForSpecificMemberAsync(memberId);
            return payments.Select(p => new PaymentDto {
                Id = p.Id,
                Amount = p.Amount,
                PaidAt = p.PaidAt,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status,
                MemberId=p.MemberId,
                MembershipPlanId=p.MembershipPlanId
            });
        }
    }
}
