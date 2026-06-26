using JournalDTO.DTOs.Lessons;
using JournalApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LessonController(ILessonService _lessonService, IAuthService _authService) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<LessonDTO>> GetById(int id)
    {
        var lesson = await _lessonService.GetLessonByIdAsync(id);
        if (lesson == null)
            return NotFound(new { message = $"Занятие с Id {id} не найдено." });

        return Ok(lesson);
    }

    [HttpGet("group/{groupId}/subject/{subjectId}")]
    public async Task<ActionResult<List<LessonDTO>>> GetByGroupAndSubject(int groupId, int subjectId)
    {
        var lessons = await _lessonService.GetLessonsByGroupAndSubjectAsync(groupId, subjectId);
        return Ok(lessons);
    }

    [HttpGet("group/{groupId}")]
    public async Task<IActionResult> GetLessonByGroup(int groupId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            // Вызов твоего сервиса, который мы восстановили шагом ранее
            var lessons = await _lessonService.GetLessonsByGroupAsync(groupId, startDate, endDate);

            if (lessons == null)
            {
                return NotFound("Расписание для указанной группы не найдено.");
            }

            return Ok(lessons);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
        }
    }

    [HttpGet("subject/{subjectId}")]
    public async Task<ActionResult<List<LessonDTO>>> GetBySubject(int subjectId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var lessons = await _lessonService.GetLessonsBySubjectAsync(subjectId, startDate, endDate);
        return Ok(lessons);
    }

    [HttpGet("{id}/students")]
    public async Task<IActionResult> GetStudentsForLesson(int id)
    {
        var students = await _lessonService.GetStudentsForLessonAsync(id);
        var result = students.Select(s => new
        {
            s.Id,
            s.Surname,
            s.Name,
            s.Patronymic
        }).ToList();

        return Ok(result);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LessonDTO>> Create([FromBody] CreateLessonDTO dto)
    {
        try
        {
            var createdLesson = await _lessonService.CreateLessonAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdLesson.Id }, createdLesson);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LessonDTO>> Update(int id, [FromBody] UpdateLessonDTO dto)
    {
        try
        {
            var updatedLesson = await _lessonService.UpdateLessonAsync(id, dto);
            if (updatedLesson == null)
                return NotFound(new { message = $"Занятие с Id {id} не найдено для обновления." });

            return Ok(updatedLesson);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _lessonService.DeleteLessonAsync(id);
        if (!result)
            return NotFound(new { message = $"Занятие с Id {id} не найдено или уже удалено." });

        return NoContent();
    }
    [HttpPost("auto-generate")]
    public async Task<IActionResult> AutoGenerateSchedule([FromBody] AutoGenerationRequestDTO request)
    {
        if (request == null)
        {
            return BadRequest(new { message = "Тело запроса не может быть пустым." });
        }

        if (request.GroupId <= 0)
        {
            return BadRequest(new { message = "Некорректный ID академической группы." });
        }

        if (request.StartDate.Date > request.EndDate.Date)
        {
            return BadRequest(new { message = "Дата начала не может быть больше даты окончания." });
        }

        if (request.TwoWeeksLessons == null || request.TwoWeeksLessons.Count == 0)
        {
            return BadRequest(new { message = "Шаблон расписания не содержит занятий для генерации." });
        }

        try
        {
            bool isGenerated = await _lessonService.AutoGenerateScheduleAsync(request);

            if (isGenerated)
            {
                return Ok(new { success = true, message = "Расписание успешно сгенерировано и размножено на указанный период." });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не удалось сгенерировать расписание." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            // Ловим критические системные сбои (например, упала БД)
            // Здесь также стоит прописать логирование: _logger.LogError(ex, "...");
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Критическая ошибка на стороне сервера при генерации расписания.",
                details = ex.Message
            });
        }
    }
    [HttpGet("student-schedule")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<List<LessonDTO>>> GetStudentSchedule([FromQuery] DateTime date)
    {
        var userLogin = User.FindFirst("Login")?.Value;
        if (string.IsNullOrEmpty(userLogin))
        {
            return Unauthorized(new { message = "Не удалось прочитать логин из токена." });
        }
        var profile = await _authService.GetProfileByLoginAsync(userLogin);
        if (profile == null || !profile.GroupId.HasValue)
        {
            return NotFound(new { message = "Академическая группа студента не найдена." });
        }
        var startDate = date.Date;
        var endDate = date.Date.AddDays(1).AddTicks(-1);

        var lessons = await _lessonService.GetLessonsByGroupAsync(profile.GroupId.Value, startDate, endDate);
        return Ok(lessons);
    }
    [HttpGet("teacher-schedule")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<List<LessonDTO>>> GetTeacherSchedule([FromQuery] DateTime date)
    {
        var userId = User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Не удалось прочитать ID из токена." });
        }
        var startDate = date.Date;
        var endDate = date.Date.AddDays(1).AddTicks(-1);
        var lessons = await _lessonService.GetLessonsByTeacherAsync(int.Parse(userId), startDate, endDate);
        return Ok(lessons);
    }
}