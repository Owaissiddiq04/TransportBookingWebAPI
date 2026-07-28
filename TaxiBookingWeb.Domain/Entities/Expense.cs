namespace TaxiBookingWeb.Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public int ExpenseTypeId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? AttachmentPath { get; set; }
    public int? BookingId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ExpenseType ExpenseType { get; set; } = null!;
    public Booking? Booking { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
