using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdvSWEProject.Models
{
    public class Member
    {
        public Guid Id { get; set; }
        [StringLength(500)]
        public string? FullName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        [StringLength(700)]
        public string? Address { get; set; }
        public DateTime JoinDate { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("MembershipPlanId")]
        public Guid MembershipPlanId { get; set; }
        public MembershipPlan? MembershipPlan { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}
