using JournalDTO.DTOs.Lessons;
using JournalApi.Models;

namespace JournalApi.Interfaces;

public interface ILessonService
{
    Task<LessonDTO?> GetLessonByIdAsync(int lessonId);
    Task<LessonDTO> CreateLessonAsync(CreateLessonDTO lessonDto);
    Task<LessonDTO?> UpdateLessonAsync(int lessonId, UpdateLessonDTO lessonDto);
    Task<bool> DeleteLessonAsync(int lessonId);
    Task<List<LessonDTO>> GetLessonsByGroupAndSubjectAsync(int groupId, int subjectId);
    Task<List<LessonDTO>> GetLessonsByGroupAsync(int groupId, DateTime? startDate, DateTime? endDate);
    Task<List<LessonDTO>> GetLessonsBySubjectAsync(int subjectId, DateTime? startDate, DateTime? endDate);
    Task<List<LessonDTO>> GetLessonsByTeacherAsync(int teacherId, DateTime? startDate, DateTime? endDate);
    Task<List<Student>> GetStudentsForLessonAsync(int lessonId);
    Task<bool> AutoGenerateScheduleAsync(AutoGenerationRequestDTO request);
}