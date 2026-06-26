using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IRegisterService
    {
        Task UserRegister(RegisterRequestDTO user, string role);
    }
}
