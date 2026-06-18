using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Interprocess.PatientManagement.IntegrationTests.Fixtures;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    static CustomWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Secret", "integration-test-secret-key-32chars!!");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "Interprocess.PatientManagement");
        Environment.SetEnvironmentVariable("Jwt__Audience", "Interprocess.PatientManagement");
        Environment.SetEnvironmentVariable("Jwt__ExpirationMinutes", "60");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "InMemory");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
                         || d.ServiceType == typeof(DbContextOptions))
                .ToList();

            foreach (var d in descriptors)
                services.Remove(d);

            var inMemoryOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(_dbName)
                .Options;

            services.AddSingleton(inMemoryOptions);
            services.AddSingleton((DbContextOptions)inMemoryOptions);
        });
    }

    public async Task SeedAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Name = "Test Admin",
                Email = "admin@test.com",
                PasswordHash = passwordHasher.Hash("Admin@123"),
                Status = StatusType.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }
}
