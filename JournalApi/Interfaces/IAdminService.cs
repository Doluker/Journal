
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Lessons;

namespace JournalAPI.Interfaces
{
    public interface IAdminService
    {
        Task<List<Log>> GetSystemLogsAsync();
        Task ClearSystemLogsAsync();
        Task<List<LessonDTO>> GetLessonsByGroupAndDateAsync(int groupId, DateTime date);
        Task CreateLessonAsync(CreateLessonDTO dto);
        Task UpdateLessonAsync(int id, UpdateLessonDTO dto);
        Task DeleteLessonAsync(int id);
        Task<List<SubjectDTO>> GetSubjectsByTeacherAsync(int teacherId);
        Task<bool> AssignSubjectToTeacherAsync(int teacherId, int subjectId);
        Task<bool> RemoveSubjectFromTeacherAsync(int teacherId, int subjectId);
    }
}