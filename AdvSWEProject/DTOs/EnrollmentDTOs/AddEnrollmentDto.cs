using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.EnrollmentDTOs
{
    public class AddEnrollmentDto
    {
        [Required]
        public Guid MemberId { get; set; }

        [Required]
        public Guid ClassId { get; set; }
    }
}
