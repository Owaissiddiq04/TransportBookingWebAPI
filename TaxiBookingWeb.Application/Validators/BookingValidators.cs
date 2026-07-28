using FluentValidation;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Domain.Enums;

namespace TaxiBookingWeb.Application.Validators;

public class BookingCreateValidator : AbstractValidator<BookingCreateDto>
{
    public BookingCreateValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MobileNumber).NotEmpty().Matches(@"^\+?[0-9]{8,15}$");
        RuleFor(x => x.PickupLocation).NotEmpty().MaximumLength(250);
        RuleFor(x => x.DropLocation).NotEmpty().MaximumLength(250);
        RuleFor(x => x.TravelTypeId).GreaterThan(0);
        RuleFor(x => x.TotalFare).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AdvanceAmount)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(x => x.TotalFare).WithMessage("Advance cannot exceed total fare");
    }
}

public class BookingUpdateValidator : AbstractValidator<BookingUpdateDto>
{
    public BookingUpdateValidator()
    {
        Include(new BookingCreateValidator());
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Status)
            .Must(s => s == BookingStatus.InProcess.ToString() || s == BookingStatus.Complete.ToString())
            .WithMessage("Status must be InProcess or Complete");
    }
}

public class ExpenseCreateValidator : AbstractValidator<ExpenseCreateDto>
{
    public ExpenseCreateValidator()
    {
        RuleFor(x => x.ExpenseTypeId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class TravelTypeCreateValidator : AbstractValidator<TravelTypeCreateDto>
{
    public TravelTypeCreateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}
