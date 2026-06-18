using Interprocess.PatientManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Interprocess.PatientManagement.Infrastructure.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.BirthDate)
            .IsRequired();

        builder.Property(p => p.Cpf)
            .IsRequired()
            .HasMaxLength(14);

        builder.HasIndex(p => p.Cpf)
            .IsUnique();

        builder.Property(p => p.Gender)
            .IsRequired();

        builder.Property(p => p.ZipCode)
            .HasMaxLength(10);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.District)
            .HasMaxLength(100);

        builder.Property(p => p.Street)
            .HasMaxLength(200);

        builder.Property(p => p.Complement)
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired();

        builder.HasMany(p => p.Attendances)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
