using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Interprocess.PatientManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Interprocess.PatientManagement.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly ApplicationDbContext _context;

    public PatientRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Patient>> GetAllAsync(string? fullName, string? cpf, StatusType? status, CancellationToken cancellationToken = default)
    {
        var query = _context.Patients.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(fullName))
            query = query.Where(p => p.FullName.Contains(fullName));

        if (!string.IsNullOrWhiteSpace(cpf))
            query = query.Where(p => p.Cpf == cpf);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        return await query.OrderBy(p => p.FullName).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCpfAsync(string cpf, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Patients.AsQueryable().Where(p => p.Cpf == cpf);

        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        await _context.Patients.AddAsync(patient, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
