using JournalDTO.DTOs.Users;
using JournalApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class StudentController(IUserService _userService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<StudentProfileDTO>> GetProfile()
    {
        var userIdClaim = User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Не удалось определить ID пользователя из токена." });
        }

        var profile = await _userService.GetStudentProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new { message = "Профиль студента не найден." });
        }

        return Ok(profile);
    }
}