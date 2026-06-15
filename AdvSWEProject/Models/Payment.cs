using System.ComponentModel.DataAnnotations.Schema;

namespace AdvSWEProject.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public double Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string? PaymentMethod { get; set; } = "Cash";
        public string? Status { get; set; }
        [ForeignKey("MemberId")]
        public Guid MemberId { get; set; }
        public Member? Member { get; set; }
        [ForeignKey("MembershipPlanId")]
        public Guid MembershipPlanId { get; set; }
        public MembershipPlan? MembershipPlan { get; set; }
    }
}
