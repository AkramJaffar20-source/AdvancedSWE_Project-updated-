using System.ComponentModel.DataAnnotations;

namespace AdvSWEProject.DTOs.AuthDTOs
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
