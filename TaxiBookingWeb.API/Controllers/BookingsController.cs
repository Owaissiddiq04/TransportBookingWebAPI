using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUser;

    public BookingsController(IBookingService bookingService, ICurrentUserService currentUser)
    {
        _bookingService = bookingService;
        _currentUser = currentUser;
    }

    // Admin sees all bookings; regular Users only see their own.
    private int? RestrictToUserId => _currentUser.IsAdmin ? null : _currentUser.UserId;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BookingDto>>>> GetAll([FromQuery] BookingFilterDto filter)
    {
        var result = await _bookingService.GetAllAsync(filter, RestrictToUserId);
        return Ok(ApiResponse<PagedResult<BookingDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<BookingDto>>> GetById(int id)
    {
        var result = await _bookingService.GetByIdAsync(id);
        return Ok(ApiResponse<BookingDto>.Ok(result));
    }

    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<ApiResponse<List<BookingHistoryDto>>>> GetHistory(int id)
    {
        var result = await _bookingService.GetHistoryAsync(id);
        return Ok(ApiResponse<List<BookingHistoryDto>>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookingDto>>> Create(BookingCreateDto dto)
    {
        var result = await _bookingService.CreateAsync(dto, _currentUser.UserId);
        return Ok(ApiResponse<BookingDto>.Ok(result, "Booking created."));
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<BookingDto>>> Update(BookingUpdateDto dto)
    {
        var result = await _bookingService.UpdateAsync(dto, _currentUser.UserId);
        return Ok(ApiResponse<BookingDto>.Ok(result, "Booking updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _bookingService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Booking deleted."));
    }
}
