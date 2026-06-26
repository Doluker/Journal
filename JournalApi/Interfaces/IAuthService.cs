using JournalApi.DTOs.Auth;
using JournalDTO.DTOs.Auth;

namespace JournalApi.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDTO> LoginAsync(LoginRequestDTO request);
    Task<TokenResponseDTO?> RefreshTokenAsync(RefreshTokenRequestDTO request);
    Task<RegisterResponseDTO> RegisterAsync(RegisterRequestDTO request);
    Task<bool> LogoutAsync(string refreshToken);
    Task<RegisterRequestDTO?> GetProfileByLoginAsync(string login);
    Task<bool> ChangePasswordAsync(string login, string oldPassword, string newPassword);
    Task<bool> UpdateUserAsync(RegisterRequestDTO request);
    Task<bool> DeleteUserAsync(string login);
    Task LogEventAsync(string message, string type = "Info");
}