using JournalDTO.DTOs.Admin;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IAdminService
    {
        Task<List<GroupDTO>> GetGroupsAsync();
        Task<List<SubjectDTO>> GetSubjectsAsync();
        Task DeleteGroupAsync(int groupId);
        Task DeleteSubjectAsync(int subjectId);
        Task DeleteUserAsync(string userLogin);
        Task SaveUserAsync(RegisterRequestDTO user, bool isNewUser);
        Task SaveGroupAsync(GroupDTO group);
        Task SaveSubjectAsync(SubjectDTO subject);
        Task<List<LogDTO>> GetLogsAsync();
        Task<bool> ClearLogsAsync();
        Task<List<LessonDTO>> GetLessonsByGroupAndDateAsync(int groupId, DateTime date);
        Task<bool> SaveLessonAsync(object lessonDto, int lessonId);
        Task<bool> DeleteLessonAsync(int lessonId);
        Task SaveSpecialityAsync(SpecialityDTO speciality);
        Task DeleteSpecialityAsync(int specialityId);
        Task<List<SubjectDTO>> GetSubjectsByTeacherAsync(int teacherId);
        Task<bool> AssignSubjectToTeacherAsync(int teacherId, int subjectId);
        Task<bool> RemoveSubjectFromTeacherAsync(int teacherId, int subjectId);
    }
}
