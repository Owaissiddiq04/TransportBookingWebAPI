namespace TaxiBookingWeb.Application.DTOs;

public class BookingCreateDto
{
    public DateTime BookingDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public string DropLocation { get; set; } = string.Empty;
    public int TravelTypeId { get; set; }
    public string? DriverName { get; set; }
    public string? VehicleNumber { get; set; }
    public decimal TotalFare { get; set; }
    public decimal AdvanceAmount { get; set; }
    public string? Notes { get; set; }
}

public class BookingUpdateDto : BookingCreateDto
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty; // InProcess | Complete
}

public class BookingDto
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public string DropLocation { get; set; } = string.Empty;
    public int TravelTypeId { get; set; }
    public string TravelTypeName { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? VehicleNumber { get; set; }
    public decimal TotalFare { get; set; }
    public decimal AdvanceAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsEditable { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookingFilterDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? TravelTypeId { get; set; }
    public string? DriverName { get; set; }
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class BookingHistoryDto
{
    public string FieldName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime ChangedAt { get; set; }
}
