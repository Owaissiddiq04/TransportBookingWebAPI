using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TaxiBookingWeb.Application.DTOs;

namespace TaxiBookingWeb.API.Helpers;

public static class ExportHelper
{
    public static byte[] BookingsToExcel(List<BookingDto> bookings)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Booking Report");

        string[] headers = { "Booking #", "Date", "Customer", "Mobile", "Pickup", "Drop",
            "Travel Type", "Driver", "Vehicle", "Total Fare", "Advance", "Remaining", "Status" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var b in bookings)
        {
            ws.Cell(row, 1).Value = b.BookingNumber;
            ws.Cell(row, 2).Value = b.BookingDate;
            ws.Cell(row, 3).Value = b.CustomerName;
            ws.Cell(row, 4).Value = b.MobileNumber;
            ws.Cell(row, 5).Value = b.PickupLocation;
            ws.Cell(row, 6).Value = b.DropLocation;
            ws.Cell(row, 7).Value = b.TravelTypeName;
            ws.Cell(row, 8).Value = b.DriverName;
            ws.Cell(row, 9).Value = b.VehicleNumber;
            ws.Cell(row, 10).Value = b.TotalFare;
            ws.Cell(row, 11).Value = b.AdvanceAmount;
            ws.Cell(row, 12).Value = b.RemainingAmount;
            ws.Cell(row, 13).Value = b.Status;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public static byte[] ExpensesToExcel(List<ExpenseDto> expenses)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Expense Report");

        string[] headers = { "Date", "Type", "Amount", "Description", "Booking #" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var e in expenses)
        {
            ws.Cell(row, 1).Value = e.ExpenseDate;
            ws.Cell(row, 2).Value = e.ExpenseTypeName;
            ws.Cell(row, 3).Value = e.Amount;
            ws.Cell(row, 4).Value = e.Description;
            ws.Cell(row, 5).Value = e.BookingNumber;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public static byte[] RevenueToExcel(List<RevenueReportRowDto> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Revenue Report");

        string[] headers = { "Period", "Bookings", "Revenue", "Received", "Remaining" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var r in rows)
        {
            ws.Cell(row, 1).Value = r.Period;
            ws.Cell(row, 2).Value = r.BookingCount;
            ws.Cell(row, 3).Value = r.Revenue;
            ws.Cell(row, 4).Value = r.Received;
            ws.Cell(row, 5).Value = r.Remaining;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public static byte[] BookingsToPdf(List<BookingDto> bookings, string title)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.Header().Text(title).FontSize(16).Bold();

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(1.5f);
                        c.RelativeColumn(1.5f); c.RelativeColumn(); c.RelativeColumn();
                        c.RelativeColumn(); c.RelativeColumn();
                    });

                    foreach (var h in new[] { "Booking #", "Date", "Customer", "Travel Type", "Fare", "Advance", "Remaining", "Status" })
                        table.Cell().Element(HeaderCell).Text(h).Bold();

                    foreach (var b in bookings)
                    {
                        table.Cell().Element(BodyCell).Text(b.BookingNumber);
                        table.Cell().Element(BodyCell).Text(b.BookingDate.ToString("yyyy-MM-dd"));
                        table.Cell().Element(BodyCell).Text(b.CustomerName);
                        table.Cell().Element(BodyCell).Text(b.TravelTypeName);
                        table.Cell().Element(BodyCell).Text(b.TotalFare.ToString("N2"));
                        table.Cell().Element(BodyCell).Text(b.AdvanceAmount.ToString("N2"));
                        table.Cell().Element(BodyCell).Text(b.RemainingAmount.ToString("N2"));
                        table.Cell().Element(BodyCell).Text(b.Status);
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" of ");
                    t.TotalPages();
                });
            });
        });

        return doc.GeneratePdf();

        static IContainer HeaderCell(IContainer c) => c.Background(Colors.Grey.Lighten2).Padding(4).BorderBottom(1);
        static IContainer BodyCell(IContainer c) => c.Padding(4).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
    }
}
