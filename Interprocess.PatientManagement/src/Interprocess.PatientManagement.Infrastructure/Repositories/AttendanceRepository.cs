using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Interprocess.PatientManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Interprocess.PatientManagement.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly ApplicationDbContext _context;

    public AttendanceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Attendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .AsNoTracking()
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Attendance>> GetAllAsync(Guid? patientId, StatusType? status, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
    {
        var query = _context.Attendances
            .AsNoTracking()
            .Include(a => a.Patient)
            .AsQueryable();

        if (patientId.HasValue)
            query = query.Where(a => a.PatientId == patientId.Value);

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (startDate.HasValue)
            query = query.Where(a => a.AttendanceDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.AttendanceDate <= endDate.Value);

        return await query.OrderByDescending(a => a.AttendanceDate).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Attendance attendance, CancellationToken cancellationToken = default)
    {
        await _context.Attendances.AddAsync(attendance, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Attendance attendance, CancellationToken cancellationToken = default)
    {
        _context.Attendances.Update(attendance);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
