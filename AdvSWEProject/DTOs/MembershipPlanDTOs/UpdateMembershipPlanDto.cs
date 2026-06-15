using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.MembershipPlanDTOs
{
    public class UpdateMembershipPlanDto
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string? Name { get; set; }

        [StringLength(700)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public double Price { get; set; }

        [Range(1, 3650)]
        public int DurationInDays { get; set; }

        public bool IsActive { get; set; }
    }
}
