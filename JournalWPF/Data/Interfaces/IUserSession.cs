using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IUserSession
    {
        string? Token { get; set; }
        string? RefreshToken { get; set; }
        string? Role { get; set; }
        string? Login { get; set; }
        bool IsAuthorized { get; }
        void Clear();
    }
}
