namespace AdvSWEProject.DTOs.TrainerDTOs
{
    public class TrainerDto
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Speciality { get; set; }
        public string? Bio { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
