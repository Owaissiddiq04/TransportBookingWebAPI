using TaxiBookingWeb.Domain.Enums;

namespace TaxiBookingWeb.Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty; // set by DB trigger, empty on insert
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public string DropLocation { get; set; } = string.Empty;
    public int TravelTypeId { get; set; }
    public string? DriverName { get; set; }
    public string? VehicleNumber { get; set; }
    public decimal TotalFare { get; set; }
    public decimal AdvanceAmount { get; set; }
    public decimal RemainingAmount { get; private set; } // DB computed column, read-only
    public string Status { get; set; } = BookingStatus.InProcess.ToString();
    public string? Notes { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public TravelType TravelType { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<BookingHistory> History { get; set; } = new List<BookingHistory>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public bool IsEditable => Status == BookingStatus.InProcess.ToString();
}
