using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Application.DTOs.Attendances;

public record AttendanceResponseDto(
    Guid Id,
    Guid PatientId,
    string PatientName,
    DateTime AttendanceDate,
    string Description,
    StatusType Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
