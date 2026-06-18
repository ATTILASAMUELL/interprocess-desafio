using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Application.DTOs.Patients;

public record PatientResponseDto(
    Guid Id,
    string FullName,
    DateOnly BirthDate,
    string Cpf,
    Gender Gender,
    string? ZipCode,
    string? City,
    string? District,
    string? Street,
    string? Complement,
    StatusType Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
