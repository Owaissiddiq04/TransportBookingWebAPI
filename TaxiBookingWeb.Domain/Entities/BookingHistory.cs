namespace TaxiBookingWeb.Domain.Entities;

public class BookingHistory
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public int? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public Booking Booking { get; set; } = null!;
}
