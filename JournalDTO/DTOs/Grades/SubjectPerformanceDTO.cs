using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalDTO.DTOs.Grades
{
    public class SubjectPerformanceDTO
    {
        public string SubjectTitle { get; set; }
        public string AverageGrade { get; set; }
        public List<string> Grades { get; set; } = new List<string>();
    }
}
