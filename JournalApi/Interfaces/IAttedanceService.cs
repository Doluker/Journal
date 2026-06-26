using JournalDTO.DTOs.Attendance;

namespace JournalApi.Interfaces;

public interface IAttendanceService
{
    Task<bool> MarkAttendanceAsync(int lessonId, List<MarkAttendanceDTO> attendanceList);
    Task<List<AttendanceDTO>> GetAttendanceForLessonAsync(int lessonId);
    Task<List<AttendanceDTO>> GetAttendanceForStudentBySubjectAsync(int studentId, int subjectId, DateTime? startDate, DateTime? endDate);
    Task<List<AttendanceDTO>> GetAttendanceForGroupBySubjectAsync(int groupId, int subjectId, DateTime? startDate, DateTime? endDate);
    Task<List<AttendanceDTO>> GetAttendanceReportAsync(int? groupId, int? subjectId, int? studentId, DateTime? startDate, DateTime? endDate);
    Task<Dictionary<int, (int totalLessons, int absences, int lateness)>> GetAttendanceSummaryForGroupAsync(int groupId, DateTime startDate, DateTime endDate);
}