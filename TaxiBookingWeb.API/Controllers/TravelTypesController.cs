using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/travel-types")]
[Authorize]
public class TravelTypesController : ControllerBase
{
    private readonly ITravelTypeService _travelTypeService;
    private readonly ICurrentUserService _currentUser;

    public TravelTypesController(ITravelTypeService travelTypeService, ICurrentUserService currentUser)
    {
        _travelTypeService = travelTypeService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TravelTypeDto>>>> GetAll([FromQuery] bool includeInactive = false)
    {
        var result = await _travelTypeService.GetAllAsync(includeInactive && _currentUser.IsAdmin);
        return Ok(ApiResponse<List<TravelTypeDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<TravelTypeDto>>> Create(TravelTypeCreateDto dto)
    {
        var result = await _travelTypeService.CreateAsync(dto, _currentUser.UserId);
        return Ok(ApiResponse<TravelTypeDto>.Ok(result, "Travel type created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<TravelTypeDto>>> Update(int id, TravelTypeCreateDto dto)
    {
        var result = await _travelTypeService.UpdateAsync(id, dto);
        return Ok(ApiResponse<TravelTypeDto>.Ok(result, "Travel type updated."));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> SetActive(int id, [FromQuery] bool isActive)
    {
        await _travelTypeService.SetActiveAsync(id, isActive);
        return Ok(ApiResponse<object>.Ok(new { }, "Status updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _travelTypeService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Travel type deleted."));
    }
}
