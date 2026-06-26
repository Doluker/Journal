using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services
{
    public class UserSession : IUserSession
    {
        public string? Token { get; set; }

        public string RefreshToken { get; set; }
        public string? Role {  get; set; }
        public string? Login { get; set; }
        public bool IsAuthorized => !string.IsNullOrEmpty(Token);
        public void Clear()
        {
            Token = null;
            Role = null;
        }
    }
}
