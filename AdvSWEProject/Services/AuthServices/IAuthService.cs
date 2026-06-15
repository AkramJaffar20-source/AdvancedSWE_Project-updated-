using AdvSWEProject.DTOs.AuthDTOs;

namespace AdvSWEProject.Services.AuthServices
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto?> RefreshTokenAsync(RefreshTokenDto refreshTokenDto);
        Task<bool> RevokeRefreshTokenAsync(RefreshTokenDto refreshTokenDto);
    }
}
