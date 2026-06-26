using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDTO> AuthAsync(LoginRequestDTO request);
        Task<BaseProfileDTO> GetMyProfile();
        Task<bool> ChangePasswordAsync(ChangePasswordRequestDTO request);
        Task<TokenResponseDTO> RefreshSessionAsync(string accessToken, string refreshToken);
    }
}
