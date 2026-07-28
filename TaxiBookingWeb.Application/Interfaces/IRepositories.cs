using System.Linq.Expressions;
using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    IQueryable<T> Query(); // AsNoTracking by default, callers compose further filters
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
}

public interface IUnitOfWork
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<Role> Roles { get; }
    IGenericRepository<RefreshToken> RefreshTokens { get; }
    IGenericRepository<Booking> Bookings { get; }
    IGenericRepository<BookingHistory> BookingHistories { get; }
    IGenericRepository<TravelType> TravelTypes { get; }
    IGenericRepository<Expense> Expenses { get; }
    IGenericRepository<ExpenseType> ExpenseTypes { get; }
    IGenericRepository<Setting> Settings { get; }
    IGenericRepository<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync();
}
