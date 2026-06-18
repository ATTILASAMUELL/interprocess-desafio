using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Application.Interfaces.Services;

public interface IPatientService
{
    Task<PatientResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<PatientResponseDto>> GetAllAsync(string? fullName, string? cpf, StatusType? status, CancellationToken cancellationToken = default);
    Task<PatientResponseDto> CreateAsync(CreatePatientDto dto, CancellationToken cancellationToken = default);
    Task<PatientResponseDto> UpdateAsync(Guid id, UpdatePatientDto dto, CancellationToken cancellationToken = default);
    Task InactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
