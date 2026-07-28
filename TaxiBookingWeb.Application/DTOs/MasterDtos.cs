namespace TaxiBookingWeb.Application.DTOs;

public class TravelTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class TravelTypeCreateDto
{
    public string Name { get; set; } = string.Empty;
}

public class ExpenseTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ExpenseCreateDto
{
    public DateTime ExpenseDate { get; set; }
    public int ExpenseTypeId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public int? BookingId { get; set; }
    // AttachmentPath is set server-side after file upload, not part of the create payload
}

public class ExpenseDto
{
    public int Id { get; set; }
    public DateTime ExpenseDate { get; set; }
    public int ExpenseTypeId { get; set; }
    public string ExpenseTypeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? AttachmentPath { get; set; }
    public int? BookingId { get; set; }
    public string? BookingNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExpenseFilterDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? ExpenseTypeId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
