using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface ICommonService
    {
        Task<List<SubjectDTO>> GetSubjectsAsync();
        Task<List<SpecialityDTO>> GetSpecialitiesAsync();
        Task<List<LessonTypeDTO>> GetLessonTypesAsync();
        Task<List<GradeDTO>> GetGradesAsync();
        Task<List<GroupDTO>> GetGroupsAsync();
        Task<List<BaseProfileDTO>> GetStudentsAsync();
        Task<List<BaseProfileDTO>> GetEmployeesAsync();
        Task<List<AdminProfileDTO>> GetAdminsAsync();
        Task<List<TeacherProfileDTO>> GetTeachersAsync();
        Task<List<CuratorProfileDTO>> GetCuratorsAsync();
    }
}