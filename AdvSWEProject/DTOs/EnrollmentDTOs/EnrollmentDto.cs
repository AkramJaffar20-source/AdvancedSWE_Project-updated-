namespace AdvSWEProject.DTOs.EnrollmentDTOs
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string? Status { get; set; } = "Active";
    }
}
