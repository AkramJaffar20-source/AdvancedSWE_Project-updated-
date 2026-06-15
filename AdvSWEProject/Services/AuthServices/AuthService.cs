using AdvSWEProject.Data;
using AdvSWEProject.DTOs.AuthDTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AdvSWEProject.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == loginDto.Username);

            if (admin == null)
                return null;

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, admin.PasswordHash);

            if (!isPasswordValid)
                return null;

            var tokenExpiresAt = GetTokenExpiration();
            var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(GetRefreshTokenExpirationDays());
            var refreshToken = GenerateRefreshToken();

            admin.RefreshToken = refreshToken;
            admin.RefreshTokenExpiresAt = refreshTokenExpiresAt;
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = GenerateJwtToken(admin.Username, tokenExpiresAt),
                RefreshToken = refreshToken,
                Username = admin.Username,
                ExpiresAt = tokenExpiresAt,
                RefreshTokenExpiresAt = refreshTokenExpiresAt
            };
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.RefreshToken == refreshTokenDto.RefreshToken);

            if (admin == null || admin.RefreshTokenExpiresAt <= DateTime.UtcNow)
                return null;

            var tokenExpiresAt = GetTokenExpiration();
            var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(GetRefreshTokenExpirationDays());
            var refreshToken = GenerateRefreshToken();

            admin.RefreshToken = refreshToken;
            admin.RefreshTokenExpiresAt = refreshTokenExpiresAt;
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = GenerateJwtToken(admin.Username, tokenExpiresAt),
                RefreshToken = refreshToken,
                Username = admin.Username,
                ExpiresAt = tokenExpiresAt,
                RefreshTokenExpiresAt = refreshTokenExpiresAt
            };
        }

        public async Task<bool> RevokeRefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.RefreshToken == refreshTokenDto.RefreshToken);

            if (admin == null)
                return false;

            admin.RefreshToken = null;
            admin.RefreshTokenExpiresAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerateJwtToken(string username, DateTime expiresAt)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private DateTime GetTokenExpiration()
        {
            var expiryHours = _configuration.GetValue<int?>("JwtSettings:ExpiryHours") ?? 8;
            return DateTime.UtcNow.AddHours(expiryHours);
        }

        private int GetRefreshTokenExpirationDays()
        {
            return _configuration.GetValue<int?>("JwtSettings:RefreshTokenExpiryDays") ?? 7;
        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
