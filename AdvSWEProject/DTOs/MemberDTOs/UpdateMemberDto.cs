using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.MemberDTOs
{
    public class UpdateMemberDto
    {
        [Required]
        [StringLength(500, MinimumLength = 2)]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [StringLength(700)]
        public string? Address { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }

        [Required]
        public Guid MembershipPlanId { get; set; }
    }
}
