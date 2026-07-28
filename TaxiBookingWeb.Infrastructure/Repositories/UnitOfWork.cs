using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Entities;
using TaxiBookingWeb.Infrastructure.Persistence;

namespace TaxiBookingWeb.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new GenericRepository<User>(context);
        Roles = new GenericRepository<Role>(context);
        RefreshTokens = new GenericRepository<RefreshToken>(context);
        Bookings = new GenericRepository<Booking>(context);
        BookingHistories = new GenericRepository<BookingHistory>(context);
        TravelTypes = new GenericRepository<TravelType>(context);
        Expenses = new GenericRepository<Expense>(context);
        ExpenseTypes = new GenericRepository<ExpenseType>(context);
        Settings = new GenericRepository<Setting>(context);
        AuditLogs = new GenericRepository<AuditLog>(context);
    }

    public IGenericRepository<User> Users { get; }
    public IGenericRepository<Role> Roles { get; }
    public IGenericRepository<RefreshToken> RefreshTokens { get; }
    public IGenericRepository<Booking> Bookings { get; }
    public IGenericRepository<BookingHistory> BookingHistories { get; }
    public IGenericRepository<TravelType> TravelTypes { get; }
    public IGenericRepository<Expense> Expenses { get; }
    public IGenericRepository<ExpenseType> ExpenseTypes { get; }
    public IGenericRepository<Setting> Settings { get; }
    public IGenericRepository<AuditLog> AuditLogs { get; }

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
