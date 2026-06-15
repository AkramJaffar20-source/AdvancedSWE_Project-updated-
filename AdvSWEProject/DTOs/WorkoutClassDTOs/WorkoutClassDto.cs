using System.Text.Json.Serialization;

namespace AdvSWEProject.DTOs.WorkoutClassDTOs
{
    public class WorkoutClassDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime ScheduledAt { get; set; }
        public int DurationInMinutes { get; set; }
        public bool IsActive { get; set; }
        public Guid TrainerId { get; set; }
        [JsonIgnore(Condition =JsonIgnoreCondition.WhenWritingNull)]
        public string? TrainerName { get; set; }

    }
}
