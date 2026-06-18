using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Domain.Entities;

public class Attendance
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public StatusType Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Patient Patient { get; set; } = null!;
}
