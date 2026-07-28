using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.API.Helpers;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    public ReportsController(IReportService reportService) => _reportService = reportService;

    [HttpGet("bookings")]
    public async Task<ActionResult<ApiResponse<List<BookingDto>>>> BookingReport([FromQuery] BookingFilterDto filter)
    {
        var result = await _reportService.GetBookingReportAsync(filter);
        return Ok(ApiResponse<List<BookingDto>>.Ok(result));
    }

    [HttpGet("bookings/export/excel")]
    public async Task<IActionResult> BookingReportExcel([FromQuery] BookingFilterDto filter)
    {
        var data = await _reportService.GetBookingReportAsync(filter);
        var bytes = ExportHelper.BookingsToExcel(data);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "booking-report.xlsx");
    }

    [HttpGet("bookings/export/pdf")]
    public async Task<IActionResult> BookingReportPdf([FromQuery] BookingFilterDto filter)
    {
        var data = await _reportService.GetBookingReportAsync(filter);
        var bytes = ExportHelper.BookingsToPdf(data, "Booking Report");
        return File(bytes, "application/pdf", "booking-report.pdf");
    }

    [HttpGet("expenses")]
    public async Task<ActionResult<ApiResponse<List<ExpenseDto>>>> ExpenseReport([FromQuery] ExpenseFilterDto filter)
    {
        var result = await _reportService.GetExpenseReportAsync(filter);
        return Ok(ApiResponse<List<ExpenseDto>>.Ok(result));
    }

    [HttpGet("expenses/export/excel")]
    public async Task<IActionResult> ExpenseReportExcel([FromQuery] ExpenseFilterDto filter)
    {
        var data = await _reportService.GetExpenseReportAsync(filter);
        var bytes = ExportHelper.ExpensesToExcel(data);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "expense-report.xlsx");
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<ApiResponse<List<RevenueReportRowDto>>>> RevenueReport(
        [FromQuery] string period, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _reportService.GetRevenueReportAsync(period, fromDate, toDate);
        return Ok(ApiResponse<List<RevenueReportRowDto>>.Ok(result));
    }

    [HttpGet("revenue/export/excel")]
    public async Task<IActionResult> RevenueReportExcel(
        [FromQuery] string period, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var data = await _reportService.GetRevenueReportAsync(period, fromDate, toDate);
        var bytes = ExportHelper.RevenueToExcel(data);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "revenue-report.xlsx");
    }
}
