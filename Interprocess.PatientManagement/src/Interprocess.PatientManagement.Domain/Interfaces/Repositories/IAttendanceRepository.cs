using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;

namespace Interprocess.PatientManagement.Domain.Interfaces.Repositories;

public interface IAttendanceRepository
{
    Task<Attendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetAllAsync(Guid? patientId, StatusType? status, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);
    Task AddAsync(Attendance attendance, CancellationToken cancellationToken = default);
    Task UpdateAsync(Attendance attendance, CancellationToken cancellationToken = default);
}
