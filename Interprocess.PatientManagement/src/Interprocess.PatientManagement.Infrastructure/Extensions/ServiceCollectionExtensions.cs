using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Interprocess.PatientManagement.Infrastructure.Data;
using Interprocess.PatientManagement.Infrastructure.Repositories;
using Interprocess.PatientManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Interprocess.PatientManagement.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        // Para trocar o provedor de CEP: crie nova implementação de IAddressService
        // e altere apenas o segundo tipo genérico de AddHttpClient abaixo.
        var cepBaseUrl = configuration["ExternalServices:AddressProvider:BaseUrl"] ?? "https://viacep.com.br/";
        services.AddHttpClient<IAddressService, ViaCepAddressService>(client =>
        {
            client.BaseAddress = new Uri(cepBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
