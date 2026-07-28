using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Application.Services;

namespace TaxiBookingWeb.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITravelTypeService, TravelTypeService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddValidatorsFromAssemblyContaining<Validators.RegisterRequestValidator>();

        return services;
    }
}
