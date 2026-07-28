using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;

namespace TaxiBookingWeb.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(string refreshToken);
}

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);
    Task DeactivateAsync(int id);
}

public interface ITravelTypeService
{
    Task<List<TravelTypeDto>> GetAllAsync(bool includeInactive = false);
    Task<TravelTypeDto> CreateAsync(TravelTypeCreateDto dto, int createdBy);
    Task<TravelTypeDto> UpdateAsync(int id, TravelTypeCreateDto dto);
    Task DeleteAsync(int id);
    Task SetActiveAsync(int id, bool isActive);
}

public interface IBookingService
{
    Task<PagedResult<BookingDto>> GetAllAsync(BookingFilterDto filter, int? restrictToUserId);
    Task<BookingDto> GetByIdAsync(int id);
    Task<List<BookingHistoryDto>> GetHistoryAsync(int bookingId);
    Task<BookingDto> CreateAsync(BookingCreateDto dto, int createdBy);
    Task<BookingDto> UpdateAsync(BookingUpdateDto dto, int changedBy);
    Task DeleteAsync(int id);
}

public interface IExpenseService
{
    Task<PagedResult<ExpenseDto>> GetAllAsync(ExpenseFilterDto filter, int? restrictToUserId);
    Task<ExpenseDto> CreateAsync(ExpenseCreateDto dto, int createdBy, string? attachmentPath);
    Task<ExpenseDto> UpdateAsync(int id, ExpenseCreateDto dto, string? attachmentPath);
    Task DeleteAsync(int id);
}

public interface IReportService
{
    Task<List<BookingDto>> GetBookingReportAsync(BookingFilterDto filter);
    Task<List<ExpenseDto>> GetExpenseReportAsync(ExpenseFilterDto filter);
    Task<List<RevenueReportRowDto>> GetRevenueReportAsync(string period, DateTime? fromDate, DateTime? toDate);
}

public interface IDashboardService
{
    Task<AdminDashboardDto> GetAdminDashboardAsync();
    Task<UserDashboardDto> GetUserDashboardAsync(int userId);
}
