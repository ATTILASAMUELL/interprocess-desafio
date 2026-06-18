using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Domain.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string? ZipCode { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Street { get; set; }
    public string? Complement { get; set; }
    public StatusType Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
