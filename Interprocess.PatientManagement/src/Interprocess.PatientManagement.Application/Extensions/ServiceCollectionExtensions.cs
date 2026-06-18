using FluentValidation;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Interprocess.PatientManagement.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}
