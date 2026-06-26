using JournalDTO.DTOs.Grades;
using JournalDTO.DTOs.Reports;

namespace JournalApi.Interfaces;

public interface IReportService
{
    Task<MonthlyReportDTO?> GetMonthlyAttendanceReportAsync(int groupId, DateTime month);
    Task<MonthlyGradeDTO?> GetMonthlyGradesReportAsync(int subjectId, DateTime month);
    Task<SessionReportDTO?> GetSessionReportAsync(int groupId, int semesterNumber, int year);
    Task<Dictionary<string, object>> GetGradeStatisticsAsync(int? subjectId, int? groupId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> ExportMonthlyAttendanceReportToExcelAsync(int groupId, DateTime month);
    Task<byte[]> ExportMonthlyAttendanceReportToPdfAsync(int groupId, DateTime month);
    Task<byte[]> ExportMonthlyGradesReportToExcelAsync(int subjectId, DateTime month);
    Task<byte[]> ExportMonthlyGradesReportToPdfAsync(int subjectId, DateTime month);
    Task<byte[]> ExportSessionReportToExcelAsync(int groupId, int semesterNumber, int year);
    Task<byte[]> ExportSessionReportToPdfAsync(int groupId, int semesterNumber, int year);
}