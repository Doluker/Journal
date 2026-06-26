using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Schedule
{
    public class ScheduleItemDTO
    {
        public string TimeStart { get; set; } = string.Empty;
        public string TimeEnd { get; set; } = string.Empty;
        public int LessonNumber { get; set; } // Для номера пары
        public string SubjectName { get; set; } = string.Empty;
        public string LessonType { get; set; } = string.Empty; // Для бэйджа
        public string RoomAndGroup { get; set; } = string.Empty; // Сюда пишем Преподавателя + Тему
    }
}
