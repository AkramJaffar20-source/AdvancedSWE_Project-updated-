using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.TrainerDTOs
{
    public class UpdateTrainerDto
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [StringLength(30)]
        public string? Phone { get; set; }

        [Required]
        [StringLength(100)]
        public string? Speciality { get; set; }

        [StringLength(700)]
        public string? Bio { get; set; }

        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
