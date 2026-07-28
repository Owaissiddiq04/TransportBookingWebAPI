namespace TaxiBookingWeb.Application.DTOs;

public class RevenueReportRowDto
{
    public string Period { get; set; } = string.Empty; // formatted label: date, "Wk 32-2026", "Jul 2026", "2026"
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
    public decimal Received { get; set; }
    public decimal Remaining { get; set; }
}

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int TotalBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int InProgressBookings { get; set; }
    public int TodaysBookings { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal MonthlyRevenue { get; set; }

    public List<MonthCountDto> MonthlyBookings { get; set; } = new();
    public List<StatusCountDto> BookingStatusBreakdown { get; set; } = new();
    public List<CategoryAmountDto> ExpenseByCategory { get; set; } = new();
    public List<BookingDto> RecentBookings { get; set; } = new();
}

public class UserDashboardDto
{
    public int TotalTrips { get; set; }
    public int CompletedTrips { get; set; }
    public int InProgressTrips { get; set; }
    public decimal TotalExpenses { get; set; }
    public List<BookingDto> RecentBookings { get; set; } = new();
    public List<BookingDto> UpcomingTrips { get; set; } = new();
}

public class MonthCountDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CategoryAmountDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
