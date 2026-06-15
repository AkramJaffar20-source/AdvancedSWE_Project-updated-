using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdvSWEProject.Models
{
    public class WorkoutClass
    {
        public Guid Id { get; set; }
        [StringLength(200)]
        public string? Name { get; set; }
        [StringLength(700)]
        public string? Description { get; set; }
        public DateTime ScheduledAt { get; set; }
        public int DurationInMinutes { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("TrainerId")]
        public Guid TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
