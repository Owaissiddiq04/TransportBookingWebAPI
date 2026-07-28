using Microsoft.EntityFrameworkCore;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Enums;

namespace TaxiBookingWeb.Application.Services;

// Mirrors SP_GetBookingReport / SP_GetExpenseReport / SP_GetRevenueReport from the DB script.
// Implemented in C# (LINQ) so the API layer stays EF-only; the SQL stored procs remain
// available for ad-hoc reporting tools or direct DB access if ever needed.
public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;
    public ReportService(IUnitOfWork uow) => _uow = uow;

    public Task<List<BookingDto>> GetBookingReportAsync(BookingFilterDto filter)
    {
        var query = _uow.Bookings.Query().Include(b => b.TravelType).AsQueryable();

        if (filter.FromDate.HasValue) query = query.Where(b => b.BookingDate.Date >= filter.FromDate.Value.Date);
        if (filter.ToDate.HasValue) query = query.Where(b => b.BookingDate.Date <= filter.ToDate.Value.Date);
        if (filter.TravelTypeId.HasValue) query = query.Where(b => b.TravelTypeId == filter.TravelTypeId.Value);
        if (!string.IsNullOrWhiteSpace(filter.DriverName)) query = query.Where(b => b.DriverName != null && b.DriverName.Contains(filter.DriverName));
        if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(b => b.Status == filter.Status);

        return Task.FromResult(query
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new BookingDto
            {
                Id = b.Id,
                BookingNumber = b.BookingNumber,
                BookingDate = b.BookingDate,
                CustomerName = b.CustomerName,
                MobileNumber = b.MobileNumber,
                PickupLocation = b.PickupLocation,
                DropLocation = b.DropLocation,
                TravelTypeId = b.TravelTypeId,
                TravelTypeName = b.TravelType.Name,
                DriverName = b.DriverName,
                VehicleNumber = b.VehicleNumber,
                TotalFare = b.TotalFare,
                AdvanceAmount = b.AdvanceAmount,
                RemainingAmount = b.RemainingAmount,
                Status = b.Status,
                Notes = b.Notes,
                IsEditable = b.IsEditable,
                CreatedAt = b.CreatedAt
            }).ToList());
    }

    public Task<List<ExpenseDto>> GetExpenseReportAsync(ExpenseFilterDto filter)
    {
        var query = _uow.Expenses.Query().Include(e => e.ExpenseType).Include(e => e.Booking).AsQueryable();

        if (filter.FromDate.HasValue) query = query.Where(e => e.ExpenseDate.Date >= filter.FromDate.Value.Date);
        if (filter.ToDate.HasValue) query = query.Where(e => e.ExpenseDate.Date <= filter.ToDate.Value.Date);
        if (filter.ExpenseTypeId.HasValue) query = query.Where(e => e.ExpenseTypeId == filter.ExpenseTypeId.Value);

        return Task.FromResult(query
            .OrderByDescending(e => e.ExpenseDate)
            .Select(e => new ExpenseDto
            {
                Id = e.Id,
                ExpenseDate = e.ExpenseDate,
                ExpenseTypeId = e.ExpenseTypeId,
                ExpenseTypeName = e.ExpenseType.Name,
                Amount = e.Amount,
                Description = e.Description,
                AttachmentPath = e.AttachmentPath,
                BookingId = e.BookingId,
                BookingNumber = e.Booking != null ? e.Booking.BookingNumber : null,
                CreatedAt = e.CreatedAt
            }).ToList());
    }

    public Task<List<RevenueReportRowDto>> GetRevenueReportAsync(string period, DateTime? fromDate, DateTime? toDate)
    {
        var query = _uow.Bookings.Query()
            .Where(b => b.Status == BookingStatus.Complete.ToString())
            .AsQueryable();

        if (fromDate.HasValue) query = query.Where(b => b.BookingDate.Date >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(b => b.BookingDate.Date <= toDate.Value.Date);

        var bookings = query.ToList();

        List<RevenueReportRowDto> result = period switch
        {
            "Daily" => bookings
                .GroupBy(b => b.BookingDate.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => new RevenueReportRowDto
                {
                    Period = g.Key.ToString("yyyy-MM-dd"),
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalFare),
                    Received = g.Sum(b => b.AdvanceAmount),
                    Remaining = g.Sum(b => b.RemainingAmount)
                }).ToList(),

            "Weekly" => bookings
                .GroupBy(b => new { Year = System.Globalization.ISOWeek.GetYear(b.BookingDate), Week = System.Globalization.ISOWeek.GetWeekOfYear(b.BookingDate) })
                .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Week)
                .Select(g => new RevenueReportRowDto
                {
                    Period = $"Week {g.Key.Week}-{g.Key.Year}",
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalFare),
                    Received = g.Sum(b => b.AdvanceAmount),
                    Remaining = g.Sum(b => b.RemainingAmount)
                }).ToList(),

            "Monthly" => bookings
                .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
                .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month)
                .Select(g => new RevenueReportRowDto
                {
                    Period = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalFare),
                    Received = g.Sum(b => b.AdvanceAmount),
                    Remaining = g.Sum(b => b.RemainingAmount)
                }).ToList(),

            "Yearly" => bookings
                .GroupBy(b => b.BookingDate.Year)
                .OrderByDescending(g => g.Key)
                .Select(g => new RevenueReportRowDto
                {
                    Period = g.Key.ToString(),
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalFare),
                    Received = g.Sum(b => b.AdvanceAmount),
                    Remaining = g.Sum(b => b.RemainingAmount)
                }).ToList(),

            _ => throw new Common.BadRequestException("Period must be Daily, Weekly, Monthly, or Yearly.")
        };

        return Task.FromResult(result);
    }
}
