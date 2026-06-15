using System.ComponentModel.DataAnnotations.Schema;

namespace AdvSWEProject.Models
{
    public class Enrollment
    {
        public Guid Id { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string? Status { get; set; } = "Active";
        [ForeignKey("MemberId")]
        public Guid MemberId { get; set; }
        public Member? Member { get; set; }
        [ForeignKey("WorkoutClassId")]
        public Guid WorkoutClassId { get; set; }
        public WorkoutClass? WorkoutClass { get; set; }
    }
}
