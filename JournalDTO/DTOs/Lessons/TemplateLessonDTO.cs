using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Lessons
{
    public class TemplateLessonDTO
    {
        public int DayOfWeek { get; set; }
        public int PairNumber { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public string LessonType { get; set; }
        public bool IsEvenWeek { get; set; }
    }
}
