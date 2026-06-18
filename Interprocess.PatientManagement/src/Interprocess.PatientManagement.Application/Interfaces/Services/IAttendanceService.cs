using Interprocess.PatientManagement.Application.DTOs.Attendances;
using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Application.Interfaces.Services;

public interface IAttendanceService
{
    Task<AttendanceResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceResponseDto>> GetAllAsync(Guid? patientId, StatusType? status, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);
    Task<AttendanceResponseDto> CreateAsync(CreateAttendanceDto dto, CancellationToken cancellationToken = default);
    Task<AttendanceResponseDto> UpdateAsync(Guid id, UpdateAttendanceDto dto, CancellationToken cancellationToken = default);
    Task InactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
