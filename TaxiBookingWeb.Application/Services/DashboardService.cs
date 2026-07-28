using Microsoft.EntityFrameworkCore;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Enums;

namespace TaxiBookingWeb.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;
    public DashboardService(IUnitOfWork uow) => _uow = uow;

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var today = DateTime.UtcNow.Date;
        var bookings = _uow.Bookings.Query().Include(b => b.TravelType).ToList();
        var expenses = _uow.Expenses.Query().Include(e => e.ExpenseType).ToList();

        var dto = new AdminDashboardDto
        {
            TotalUsers = (await _uow.Users.GetAllAsync()).Count,
            TotalBookings = bookings.Count,
            CompletedBookings = bookings.Count(b => b.Status == BookingStatus.Complete.ToString()),
            InProgressBookings = bookings.Count(b => b.Status == BookingStatus.InProcess.ToString()),
            TodaysBookings = bookings.Count(b => b.BookingDate.Date == today),
            TotalExpenses = expenses.Sum(e => e.Amount),
            MonthlyRevenue = bookings
                .Where(b => b.Status == BookingStatus.Complete.ToString()
                            && b.BookingDate.Year == today.Year && b.BookingDate.Month == today.Month)
                .Sum(b => b.TotalFare)
        };

        dto.MonthlyBookings = bookings
            .Where(b => b.BookingDate >= today.AddMonths(-12))
            .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthCountDto { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
            .ToList();

        dto.BookingStatusBreakdown = bookings
            .GroupBy(b => b.Status)
            .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
            .ToList();

        dto.ExpenseByCategory = expenses
            .GroupBy(e => e.ExpenseType.Name)
            .Select(g => new CategoryAmountDto { Category = g.Key, Total = g.Sum(e => e.Amount) })
            .ToList();

        dto.RecentBookings = bookings
            .OrderByDescending(b => b.CreatedAt)
            .Take(10)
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
                TravelTypeName = b.TravelType?.Name ?? string.Empty,
                DriverName = b.DriverName,
                VehicleNumber = b.VehicleNumber,
                TotalFare = b.TotalFare,
                AdvanceAmount = b.AdvanceAmount,
                RemainingAmount = b.RemainingAmount,
                Status = b.Status,
                Notes = b.Notes,
                IsEditable = b.IsEditable,
                CreatedAt = b.CreatedAt
            }).ToList();

        return dto;
    }

    public Task<UserDashboardDto> GetUserDashboardAsync(int userId)
    {
        var now = DateTime.UtcNow;
        var bookings = _uow.Bookings.Query().Include(b => b.TravelType).Where(b => b.CreatedBy == userId).ToList();
        var expenses = _uow.Expenses.Query().Where(e => e.CreatedBy == userId).ToList();

        BookingDto ToDto(Domain.Entities.Booking b) => new()
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            BookingDate = b.BookingDate,
            CustomerName = b.CustomerName,
            MobileNumber = b.MobileNumber,
            PickupLocation = b.PickupLocation,
            DropLocation = b.DropLocation,
            TravelTypeId = b.TravelTypeId,
            TravelTypeName = b.TravelType?.Name ?? string.Empty,
            DriverName = b.DriverName,
            VehicleNumber = b.VehicleNumber,
            TotalFare = b.TotalFare,
            AdvanceAmount = b.AdvanceAmount,
            RemainingAmount = b.RemainingAmount,
            Status = b.Status,
            Notes = b.Notes,
            IsEditable = b.IsEditable,
            CreatedAt = b.CreatedAt
        };

        var dto = new UserDashboardDto
        {
            TotalTrips = bookings.Count,
            CompletedTrips = bookings.Count(b => b.Status == BookingStatus.Complete.ToString()),
            InProgressTrips = bookings.Count(b => b.Status == BookingStatus.InProcess.ToString()),
            TotalExpenses = expenses.Sum(e => e.Amount),
            RecentBookings = bookings.OrderByDescending(b => b.CreatedAt).Take(10).Select(ToDto).ToList(),
            UpcomingTrips = bookings
                .Where(b => b.Status == BookingStatus.InProcess.ToString() && b.BookingDate >= now)
                .OrderBy(b => b.BookingDate)
                .Take(10)
                .Select(ToDto)
                .ToList()
        };

        return Task.FromResult(dto);
    }
}
