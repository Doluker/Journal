using AutoMapper;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using JournalApi.Interfaces;
using JournalAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class AdminController(ICommonService _commonService, IMapper _mapper, IUserService _userService, IAuthService _authService, IAdminService _adminService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<AdminProfileDTO>> GetProfile()
    {
        var userIdClaim = User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Не удалось определить ID пользователя из токена." });
        }

        var profile = await _userService.GetAdminProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new { message = "Профиль администратора не найден или должность не соответствует." });
        }

        return Ok(profile);
    }
    [HttpPost("subjects")]
    public async Task<IActionResult> CreateSubject([FromBody] SubjectDTO dto)
    {
        var entity = _mapper.Map<Subject>(dto);
        await _commonService.CreateAsync(entity);
        return CreatedAtAction(nameof(CommonController.GetSubjects), "Common", new { id = entity.Id }, dto);
    }
    [HttpPut("subjects/{id}")]
    public async Task<IActionResult> UpdateSubject(int id, [FromBody] SubjectDTO dto)
    {
        await _commonService.EditAsync<Subject, SubjectDTO>(id, dto);
        return NoContent();
    }
    [HttpDelete("subjects/{id}")]
    public async Task<IActionResult> DeleteSubject(int id)
    {
        await _commonService.DeleteAsync<Subject>(id);
        return NoContent();
    }
    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup([FromBody] GroupDTO dto)
    {
        var entity = _mapper.Map<Group>(dto);
        await _commonService.CreateAsync(entity);
        return CreatedAtAction(nameof(CommonController.GetSubjects), "Common", new { id = entity.Id }, dto);
    }
    [HttpPut("groups/{id}")]
    public async Task<IActionResult> UpdateGroup(int id, [FromBody] GroupDTO dto)
    {
        await _commonService.EditAsync<Group, GroupDTO>(id, dto);
        return NoContent();
    }
    [HttpDelete("groups/{id}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        await _commonService.DeleteAsync<Group>(id);
        return NoContent();
    }
    [HttpPost("specialities")]
    public async Task<IActionResult> CreateSpeciality([FromBody] SpecialityDTO dto)
    {
        var entity = _mapper.Map<Speciality>(dto);
        await _commonService.CreateAsync(entity);
        return Ok(dto);
    }
    [HttpDelete("specialities/{id}")]
    public async Task<IActionResult> DeleteSpeciality(int id)
    {
        await _commonService.DeleteAsync<Speciality>(id);
        return NoContent();
    }
    [HttpPut("specialities/{id}")]
    public async Task<IActionResult> UpdateSpeciality(int id, [FromBody] SpecialityDTO dto)
    {
        await _commonService.EditAsync<Speciality, SpecialityDTO>(id, dto);
        return NoContent();
    }
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] RegisterRequestDTO dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Логин и пароль обязательны для заполнения.");
        }
        try
        {
            await _authService.RegisterAsync(dto);
            return Ok(new { message = "Пользователь успешно создан." });
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка при создании пользователя: {ex.Message}");
        }
    }

    [HttpPut("users/{login}")]
    public async Task<IActionResult> UpdateUser(string login, [FromBody] RegisterRequestDTO dto)
    {
        if (dto == null || login != dto.Login)
        {
            return BadRequest("Некорректные данные или логин пользователя не совпадает.");
        }
        try
        {
            await _authService.UpdateUserAsync(dto); 
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка при обновлении пользователя: {ex.Message}");
        }
    }

    [HttpDelete("users/{login}")]
    public async Task<IActionResult> DeleteUser(string login)
    {
        try
        {
            await _authService.DeleteUserAsync(login);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка при удалении пользователя: {ex.Message}");
        }
    }
    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs()
    {
        var logs = await _adminService.GetSystemLogsAsync();
        return Ok(logs);
    }

    [HttpPost("logs/clear")]
    public async Task<IActionResult> ClearLogs()
    {
        await _adminService.ClearSystemLogsAsync();
        return Ok(new { message = "Логи успешно очищены" });
    }
    [HttpGet("teachers/{teacherId}/subjects")]
    public async Task<IActionResult> GetTeacherSubjects(int teacherId)
    {
        var result = await _adminService.GetSubjectsByTeacherAsync(teacherId);
        return Ok(result);
    }

    [HttpPost("teachers/{teacherId}/subjects/{subjectId}")]
    public async Task<IActionResult> AssignSubject(int teacherId, int subjectId)
    {
        var success = await _adminService.AssignSubjectToTeacherAsync(teacherId, subjectId);
        if (!success) return BadRequest("Не удалось привязать дисциплину.");
        return Ok();
    }

    [HttpDelete("teachers/{teacherId}/subjects/{subjectId}")]
    public async Task<IActionResult> RemoveSubject(int teacherId, int subjectId)
    {
        var success = await _adminService.RemoveSubjectFromTeacherAsync(teacherId, subjectId);
        if (!success) return BadRequest("Не удалось удалить привязку.");
        return Ok();
    }
}