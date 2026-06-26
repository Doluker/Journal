using JournalDTO.DTOs.Users;

namespace JournalApi.Interfaces
{
    public interface IUserService
    {
        Task<StudentProfileDTO?> GetStudentProfileAsync(int userId);
        Task<TeacherProfileDTO?> GetTeacherProfileAsync(int userId);
        Task<CuratorProfileDTO?> GetCuratorProfileAsync(int userId);
        Task<AdminProfileDTO?> GetAdminProfileAsync(int userId);
        Task<object?> GetProfileAsync(int userId, string role);
    }
}
