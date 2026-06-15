using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.Models
{
    public class MembershipPlan
    {
        public Guid Id { get; set; }
        [StringLength(200)]
        public string? Name { get; set; }
        [StringLength(700)]
        public string? Description { get; set; }
        public double Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Member>? Members { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}
