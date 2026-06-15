using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.WorkoutClassDTOs
{
    public class UpdateWorkoutClassDto
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string? Name { get; set; }

        [StringLength(700)]
        public string? Description { get; set; }

        public DateTime ScheduledAt { get; set; }

        [Range(1, 1440)]
        public int DurationInMinutes { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public Guid TrainerId { get; set; }
    }
}
