using JournalDTO.DTOs.Grades;

namespace JournalApi.Interfaces;

public interface IGradeService
{
    Task<bool> AddGradesAsync(int lessonId, List<CreateGradeDTO> gradesDto);
    Task<List<StudentGradeDTO>> GetGradesForLessonAsync(int lessonId);
    Task<List<StudentGradeDTO>> GetGradesForStudentBySubjectAsync(int studentId, int subjectId, DateTime? startDate, DateTime? endDate);
    Task<Dictionary<string, double>> GetAverageGradesForStudentAsync(int studentId, DateTime? startDate, DateTime? endDate);
    Task<List<StudentGradeDTO>> GetGradeReportAsync(int? groupId, int? subjectId, int? studentId, DateTime? startDate, DateTime? endDate);
    Task<Dictionary<string, double>> GetAverageGradesForGroupAsync(int groupId, DateTime startDate, DateTime endDate);
}