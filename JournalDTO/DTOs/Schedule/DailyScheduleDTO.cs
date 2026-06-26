using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Schedule
{
    public class DailyScheduleDTO
    {
        public DateTime Date { get; set; }
        public string DayOfWeekName { get; set; } = string.Empty;
        public List<ScheduleItemDTO> Lessons { get; set; } = new();
    }
}
