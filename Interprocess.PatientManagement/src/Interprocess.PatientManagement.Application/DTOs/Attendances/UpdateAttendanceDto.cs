using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Application.DTOs.Attendances;

public record UpdateAttendanceDto(
    Guid PatientId,
    DateTime AttendanceDate,
    string Description,
    StatusType Status
);
