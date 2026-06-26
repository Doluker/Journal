using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Grades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IJournalService
    {
        Task<List<SubjectDTO>> GetSubjectsByGroupAsync(int groupId);
        Task<List<DateTime>> GetLessonDatesAsync(int groupId, int subjectId);
        Task<List<StudentGradeDTO>> GetJournalGradesAsync(int groupId, int subjectId);
        Task<bool> SaveGradeAsync(int lessonId, List<CreateGradeDTO> gradesDto);
        Task<List<StudentGradeDTO>> GetStudentGradesBySubjectAsync(int subjectId);
    }
}
