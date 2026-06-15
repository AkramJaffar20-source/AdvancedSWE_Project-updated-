using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.MemberDTOs
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }
        public Guid MembershipPlanId { get; set; }
        public string? MembershipPlanName { get; set; }


    }
}
