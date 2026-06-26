using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Lessons
{
    public class AutoGenerationRequestDTO
    {
        public int GroupId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<TemplateLessonDTO> TwoWeeksLessons { get; set; }
    }
}
