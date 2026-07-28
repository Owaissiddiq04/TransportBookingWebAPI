using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Entities;
using TaxiBookingWeb.Domain.Enums;

namespace TaxiBookingWeb.Application.Services;

// NOTE: Application references Microsoft.EntityFrameworkCore purely for the
// IQueryable.Include() extension method used below - no direct DbContext/provider coupling.
public class BookingService : IBookingService
{
    private readonly IUnitOfWork _uow;

    private readonly ILogger<BookingService> _logger;
    private readonly ICurrentUserService _currentUser;

    public BookingService(IUnitOfWork uow, ILogger<BookingService> logger, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
        _logger = logger;
    }


    public Task<PagedResult<BookingDto>> GetAllAsync(BookingFilterDto filter, int? restrictToUserId)
    {
        IQueryable<Booking> query = _uow.Bookings.Query().Include(b => b.TravelType);

        if (restrictToUserId.HasValue)
            query = query.Where(b => b.CreatedBy == restrictToUserId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(b => b.BookingDate.Date >= filter.FromDate.Value.Date);
        if (filter.ToDate.HasValue)
            query = query.Where(b => b.BookingDate.Date <= filter.ToDate.Value.Date);
        if (filter.TravelTypeId.HasValue)
            query = query.Where(b => b.TravelTypeId == filter.TravelTypeId.Value);
        if (!string.IsNullOrWhiteSpace(filter.DriverName))
            query = query.Where(b => b.DriverName != null && b.DriverName.Contains(filter.DriverName));
        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(b => b.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(b => b.CustomerName.Contains(filter.Search) ||
                                      b.MobileNumber.Contains(filter.Search) ||
                                      b.BookingNumber.Contains(filter.Search));

        var totalCount = query.Count();

        var items = query
            .OrderByDescending(b => b.BookingDate)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(MapToDto)
            .ToList();

        return Task.FromResult(new PagedResult<BookingDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    public async Task<BookingDto> GetByIdAsync(int id)
    {
        var booking = _uow.Bookings.Query().Include(b => b.TravelType).FirstOrDefault(b => b.Id == id)
          ?? throw new NotFoundException("Booking not found.");

        if (!_currentUser.IsAdmin && booking.CreatedBy != _currentUser.UserId)
            throw new NotFoundException("Booking not found."); // don't reveal existence of others' bookings

        return await Task.FromResult(MapToDto(booking));
    }

    public Task<List<BookingHistoryDto>> GetHistoryAsync(int bookingId)
    {
        return Task.FromResult(_uow.BookingHistories.Query()
            .Where(h => h.BookingId == bookingId)
            .OrderByDescending(h => h.ChangedAt)
            .Select(h => new BookingHistoryDto
            {
                FieldName = h.FieldName,
                OldValue = h.OldValue,
                NewValue = h.NewValue,
                ChangedAt = h.ChangedAt
            }).ToList());
    }

    public async Task<BookingDto> CreateAsync(BookingCreateDto dto, int createdBy)
    {
        var travelTypeExists = await _uow.TravelTypes.ExistsAsync(t => t.Id == dto.TravelTypeId && t.IsActive);
        if (!travelTypeExists) throw new BadRequestException("Selected travel type is invalid or inactive.");

        var booking = new Booking
        {
            BookingDate = dto.BookingDate == default ? DateTime.UtcNow : dto.BookingDate,
            CustomerName = dto.CustomerName,
            MobileNumber = dto.MobileNumber,
            PickupLocation = dto.PickupLocation,
            DropLocation = dto.DropLocation,
            TravelTypeId = dto.TravelTypeId,
            DriverName = dto.DriverName,
            VehicleNumber = dto.VehicleNumber,
            TotalFare = dto.TotalFare,
            AdvanceAmount = dto.AdvanceAmount,
            Status = BookingStatus.InProcess.ToString(),
            Notes = dto.Notes,
            CreatedBy = createdBy
        };

        try
        {
            await _uow.Bookings.AddAsync(booking);
            await _uow.SaveChangesAsync(); // DB trigger assigns BookingNumber on insert
        }
        catch (Exception ex)
        {
            throw; // stack trace preserved; ExceptionMiddleware still maps it to the right HTTP response
        }

        return await GetByIdAsync(booking.Id);
    }

    public async Task<BookingDto> UpdateAsync(BookingUpdateDto dto, int changedBy)
    {
        var booking = await _uow.Bookings.GetByIdAsync(dto.Id) ?? throw new NotFoundException("Booking not found.");

        if (!booking.IsEditable)
            throw new ConflictException("This booking is marked Complete and is read-only.");

        var travelTypeExists = await _uow.TravelTypes.ExistsAsync(t => t.Id == dto.TravelTypeId && t.IsActive);
        if (!travelTypeExists) throw new BadRequestException("Selected travel type is invalid or inactive.");

        booking.BookingDate = dto.BookingDate;
        booking.CustomerName = dto.CustomerName;
        booking.MobileNumber = dto.MobileNumber;
        booking.PickupLocation = dto.PickupLocation;
        booking.DropLocation = dto.DropLocation;
        booking.TravelTypeId = dto.TravelTypeId;
        booking.DriverName = dto.DriverName;
        booking.VehicleNumber = dto.VehicleNumber;
        booking.TotalFare = dto.TotalFare;
        booking.AdvanceAmount = dto.AdvanceAmount;
        booking.Status = dto.Status;
        booking.Notes = dto.Notes;
        booking.UpdatedAt = DateTime.UtcNow;

        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync(); // DB trigger logs field-level diffs into BookingHistory

        return await GetByIdAsync(booking.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _uow.Bookings.GetByIdAsync(id) ?? throw new NotFoundException("Booking not found.");
        if (booking.Status == BookingStatus.Complete.ToString())
            throw new ConflictException("Completed bookings cannot be deleted.");

        _uow.Bookings.Remove(booking);
        await _uow.SaveChangesAsync();
    }

    private static BookingDto MapToDto(Booking b) => new()
    {
        Id = b.Id,
        BookingNumber = b.BookingNumber,
        BookingDate = b.BookingDate,
        CustomerName = b.CustomerName,
        MobileNumber = b.MobileNumber,
        PickupLocation = b.PickupLocation,
        DropLocation = b.DropLocation,
        TravelTypeId = b.TravelTypeId,
        TravelTypeName = b.TravelType != null ? b.TravelType.Name : string.Empty,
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
}
