using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetAll()
    {
        var result = await _userService.GetAllAsync();
        return Ok(ApiResponse<List<UserDto>>.Ok(result));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(int id, UpdateUserDto dto)
    {
        var result = await _userService.UpdateAsync(id, dto);
        return Ok(ApiResponse<UserDto>.Ok(result, "User updated."));
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id)
    {
        await _userService.DeactivateAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "User deactivated."));
    }
}
