using Microsoft.EntityFrameworkCore;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IUnitOfWork _uow;
    public ExpenseService(IUnitOfWork uow) => _uow = uow;

    public Task<PagedResult<ExpenseDto>> GetAllAsync(ExpenseFilterDto filter, int? restrictToUserId)
    {
        IQueryable<Expense> query = _uow.Expenses.Query().Include(e => e.ExpenseType).Include(e => e.Booking);

        if (restrictToUserId.HasValue)
            query = query.Where(e => e.CreatedBy == restrictToUserId.Value);
        if (filter.FromDate.HasValue)
            query = query.Where(e => e.ExpenseDate.Date >= filter.FromDate.Value.Date);
        if (filter.ToDate.HasValue)
            query = query.Where(e => e.ExpenseDate.Date <= filter.ToDate.Value.Date);
        if (filter.ExpenseTypeId.HasValue)
            query = query.Where(e => e.ExpenseTypeId == filter.ExpenseTypeId.Value);

        var totalCount = query.Count();
        var items = query
            .OrderByDescending(e => e.ExpenseDate)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(MapToDto)
            .ToList();

        return Task.FromResult(new PagedResult<ExpenseDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    public async Task<ExpenseDto> CreateAsync(ExpenseCreateDto dto, int createdBy, string? attachmentPath)
    {
        var typeExists = await _uow.ExpenseTypes.ExistsAsync(t => t.Id == dto.ExpenseTypeId && t.IsActive);
        if (!typeExists) throw new BadRequestException("Selected expense type is invalid or inactive.");

        if (dto.BookingId.HasValue)
        {
            var bookingExists = await _uow.Bookings.ExistsAsync(b => b.Id == dto.BookingId.Value);
            if (!bookingExists) throw new BadRequestException("Referenced booking does not exist.");
        }

        var expense = new Expense
        {
            ExpenseDate = dto.ExpenseDate == default ? DateTime.UtcNow : dto.ExpenseDate,
            ExpenseTypeId = dto.ExpenseTypeId,
            Amount = dto.Amount,
            Description = dto.Description,
            AttachmentPath = attachmentPath,
            BookingId = dto.BookingId,
            CreatedBy = createdBy
        };

        await _uow.Expenses.AddAsync(expense);
        await _uow.SaveChangesAsync();

        var saved = _uow.Expenses.Query().Include(e => e.ExpenseType).Include(e => e.Booking)
            .First(e => e.Id == expense.Id);
        return MapToDto(saved);
    }

    public async Task<ExpenseDto> UpdateAsync(int id, ExpenseCreateDto dto, string? attachmentPath)
    {
        var expense = await _uow.Expenses.GetByIdAsync(id) ?? throw new NotFoundException("Expense not found.");

        expense.ExpenseDate = dto.ExpenseDate;
        expense.ExpenseTypeId = dto.ExpenseTypeId;
        expense.Amount = dto.Amount;
        expense.Description = dto.Description;
        expense.BookingId = dto.BookingId;
        if (attachmentPath != null) expense.AttachmentPath = attachmentPath;

        _uow.Expenses.Update(expense);
        await _uow.SaveChangesAsync();

        var saved = _uow.Expenses.Query().Include(e => e.ExpenseType).Include(e => e.Booking)
            .First(e => e.Id == expense.Id);
        return MapToDto(saved);
    }

    public async Task DeleteAsync(int id)
    {
        var expense = await _uow.Expenses.GetByIdAsync(id) ?? throw new NotFoundException("Expense not found.");
        _uow.Expenses.Remove(expense);
        await _uow.SaveChangesAsync();
    }

    private static ExpenseDto MapToDto(Expense e) => new()
    {
        Id = e.Id,
        ExpenseDate = e.ExpenseDate,
        ExpenseTypeId = e.ExpenseTypeId,
        ExpenseTypeName = e.ExpenseType != null ? e.ExpenseType.Name : string.Empty,
        Amount = e.Amount,
        Description = e.Description,
        AttachmentPath = e.AttachmentPath,
        BookingId = e.BookingId,
        BookingNumber = e.Booking != null ? e.Booking.BookingNumber : null,
        CreatedAt = e.CreatedAt
    };
}
