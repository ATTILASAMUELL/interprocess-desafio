using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Interprocess.PatientManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        if (await context.Users.AnyAsync()) return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Name = "Administrator",
            Email = "admin@interprocess.com",
            PasswordHash = passwordHasher.Hash("Admin@123"),
            Status = StatusType.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();
    }
}
