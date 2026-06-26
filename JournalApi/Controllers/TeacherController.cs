using JournalDTO.DTOs.Users;
using JournalApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Teacher")]
public class TeacherController(IUserService _userService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<TeacherProfileDTO>> GetProfile()
    {
        var userIdClaim = User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Не удалось определить ID пользователя из токена." });
        }

        var profile = await _userService.GetTeacherProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new { message = "Профиль преподавателя не найден или должность не соответствует." });
        }

        return Ok(profile);
    }
}