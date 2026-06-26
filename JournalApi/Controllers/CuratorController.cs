using AutoMapper;
using JournalApi.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "CuratorOnly")]
public class CuratorController(IUserService _userService, ICommonService _commonService, IMapper _mapper) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<CuratorProfileDTO>> GetProfile()
    {
        var userIdClaim = User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Не удалось определить ID пользователя из токена." });
        }
        var profile = await _userService.GetCuratorProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new { message = "Профиль куратора не найден или должность не соответствует." });
        }
        return Ok(profile);
    }
    [HttpGet("my-groups")]
    [Authorize(Roles = "Curator")]
    public async Task<ActionResult<List<GroupDTO>>> GetMyGroups()
    {
        var userIdClaim = User.FindFirst("Id")?.Value;
        if (!int.TryParse(userIdClaim, out int curatorId))
            return Unauthorized();
        var data = await _commonService.GetAllAsync<Group>();
        var myGroups = data
            .Where(g => g.CuratorId == curatorId)
            .ToList();
        var allGroups = _mapper.Map<List<GroupDTO>>(myGroups);
        return Ok(allGroups);
    }
}