using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.Models
{
    public class Trainer
    {
        public Guid Id { get; set; }
        [StringLength(200)]
        public string? FullName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
        [StringLength(100)]
        public string? Speciality { get; set; }
        [StringLength(700)]
        public string? Bio { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
        public ICollection<WorkoutClass>? WorkoutClasses;
    }
}
