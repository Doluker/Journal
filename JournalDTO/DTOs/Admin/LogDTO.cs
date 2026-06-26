using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Admin
{
    public class LogDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Message { get; set; } = null!;
        public string Type { get; set; } = null!;
    }
}
