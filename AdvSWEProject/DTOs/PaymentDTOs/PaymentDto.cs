namespace AdvSWEProject.DTOs.PaymentDTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public double Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string? PaymentMethod { get; set; } = "Cash";
        public string? Status { get; set; }
        public Guid MemberId { get; set; }
        public Guid MembershipPlanId { get; set; }

    }
}
