using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.PaymentDTOs
{
    public class AddPaymentDto
    {
        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }

        public DateTime PaidAt { get; set; }

        [Required]
        [StringLength(50)]
        public string? PaymentMethod { get; set; } = "Cash";

        [Required]
        [StringLength(50)]
        public string? Status { get; set; } = "Completed";

        [Required]
        public Guid MemberId { get; set; }

        [Required]
        public Guid MembershipPlanId { get; set; }
    }
}
