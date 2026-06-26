using JournalApi.Interfaces;
using JournalDTO.DTOs.Grades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GradeController(IGradeService _gradeService) : ControllerBase
{
    [HttpGet("lesson/{lessonId}")]
    [Authorize(Roles = "Admin,Teacher,Curator")]
    public async Task<ActionResult<List<StudentGradeDTO>>> GetGradesForLesson(int lessonId)
    {
        var grades = await _gradeService.GetGradesForLessonAsync(lessonId);
        return Ok(grades);
    }

    [HttpPost("lesson/{lessonId}")]
    [Authorize(Roles = "Admin,Teacher,Curator")]
    public async Task<IActionResult> AddGrades(int lessonId, [FromBody] List<CreateGradeDTO> gradesDto)
    {
        var result = await _gradeService.AddGradesAsync(lessonId, gradesDto);
        if (!result)
            return NotFound(new { message = $"Занятие с Id {lessonId} не найдено." });

        return Ok(new { message = "Оценки успешно выставлены." });
    }
    [HttpGet("report")]
    [Authorize(Roles = "Admin,Teacher,Curator")]
    public async Task<ActionResult<List<StudentGradeDTO>>> GetGradeReport(
        [FromQuery] int? groupId,
        [FromQuery] int? subjectId,
        [FromQuery] int? studentId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var report = await _gradeService.GetGradeReportAsync(groupId, subjectId, studentId, startDate, endDate);
        return Ok(report);
    }

    // Средний балл по предметам для конкретной группы за период
    [HttpGet("group/{groupId}/average")]
    [Authorize(Roles = "Admin,Teacher,Curator")]
    public async Task<ActionResult<Dictionary<string, double>>> GetAverageGradesForGroup(
        int groupId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var averageGrades = await _gradeService.GetAverageGradesForGroupAsync(groupId, startDate, endDate);
        return Ok(averageGrades);
    }

    // Просмотр оценок конкретного студента по конкретному предмету (для сотрудников)
    [HttpGet("student/{studentId}/subject/{subjectId}")]
    [Authorize(Roles = "Admin,Teacher,Curator")]
    public async Task<ActionResult<List<StudentGradeDTO>>> GetStudentGradesBySubject(
        int studentId,
        int subjectId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var grades = await _gradeService.GetGradesForStudentBySubjectAsync(studentId, subjectId, startDate, endDate);
        return Ok(grades);
    }


    // ==========================================
    // 2. ИЗОЛИРОВАННЫЕ ЭНДПОИНТЫ ДЛЯ СТУДЕНТОВ
    // ==========================================

    // Студент смотрит свои оценки по конкретному предмету
    [HttpGet("my/subject/{subjectId}")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<List<StudentGradeDTO>>> GetMyGradesBySubject(
        int subjectId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var studentIdClaim = User.FindFirst("Id")?.Value;
        if (!int.TryParse(studentIdClaim, out int studentId))
            return Unauthorized(new { message = "Не удалось определить ID студента из токена." });

        var grades = await _gradeService.GetGradesForStudentBySubjectAsync(studentId, subjectId, startDate, endDate);
        return Ok(grades);
    }

    // Студент смотрит свои средние баллы по всем предметам
    [HttpGet("my/average")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<Dictionary<string, double>>> GetMyAverageGrades(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var studentIdClaim = User.FindFirst("Id")?.Value;
        if (!int.TryParse(studentIdClaim, out int studentId))
            return Unauthorized(new { message = "Не удалось определить ID студента из токена." });

        var averages = await _gradeService.GetAverageGradesForStudentAsync(studentId, startDate, endDate);
        return Ok(averages);
    }
}