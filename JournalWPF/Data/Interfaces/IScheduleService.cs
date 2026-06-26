using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IScheduleService
    {
        Task<List<LessonDTO>> GetStudentScheduleAsync(DateTime date);
        Task<List<LessonDTO>> GetTeacherScheduleAsync(DateTime date);
    }
}
