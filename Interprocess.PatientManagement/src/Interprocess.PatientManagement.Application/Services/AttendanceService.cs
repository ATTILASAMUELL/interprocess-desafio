using Interprocess.PatientManagement.Application.DTOs.Attendances;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;

namespace Interprocess.PatientManagement.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IPatientRepository _patientRepository;

    public AttendanceService(IAttendanceRepository attendanceRepository, IPatientRepository patientRepository)
    {
        _attendanceRepository = attendanceRepository;
        _patientRepository = patientRepository;
    }

    public async Task<AttendanceResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id, cancellationToken);
        return attendance is null ? null : MapToResponse(attendance);
    }

    public async Task<IEnumerable<AttendanceResponseDto>> GetAllAsync(Guid? patientId, StatusType? status, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
    {
        var attendances = await _attendanceRepository.GetAllAsync(patientId, status, startDate, endDate, cancellationToken);
        return attendances.Select(MapToResponse);
    }

    public async Task<AttendanceResponseDto> CreateAsync(CreateAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(dto.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException($"Paciente com id {dto.PatientId} não encontrado.");

        if (patient.Status != StatusType.Active)
            throw new InvalidOperationException("Apenas pacientes ativos podem receber atendimentos.");

        if (dto.AttendanceDate > DateTime.UtcNow)
            throw new InvalidOperationException("A data do atendimento não pode ser futura.");

        var attendance = new Attendance
        {
            Id = Guid.NewGuid(),
            PatientId = dto.PatientId,
            AttendanceDate = dto.AttendanceDate,
            Description = dto.Description,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _attendanceRepository.AddAsync(attendance, cancellationToken);

        attendance.Patient = patient;
        return MapToResponse(attendance);
    }

    public async Task<AttendanceResponseDto> UpdateAsync(Guid id, UpdateAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Atendimento com id {id} não encontrado.");

        var patient = await _patientRepository.GetByIdAsync(dto.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException($"Paciente com id {dto.PatientId} não encontrado.");

        if (dto.AttendanceDate > DateTime.UtcNow)
            throw new InvalidOperationException("A data do atendimento não pode ser futura.");

        attendance.PatientId = dto.PatientId;
        attendance.AttendanceDate = dto.AttendanceDate;
        attendance.Description = dto.Description;
        attendance.Status = dto.Status;
        attendance.UpdatedAt = DateTime.UtcNow;

        await _attendanceRepository.UpdateAsync(attendance, cancellationToken);

        attendance.Patient = patient;
        return MapToResponse(attendance);
    }

    public async Task InactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Atendimento com id {id} não encontrado.");

        attendance.Status = StatusType.Inactive;
        attendance.UpdatedAt = DateTime.UtcNow;

        await _attendanceRepository.UpdateAsync(attendance, cancellationToken);
    }

    private static AttendanceResponseDto MapToResponse(Attendance attendance) =>
        new(
            attendance.Id,
            attendance.PatientId,
            attendance.Patient?.FullName ?? string.Empty,
            attendance.AttendanceDate,
            attendance.Description,
            attendance.Status,
            attendance.CreatedAt,
            attendance.UpdatedAt
        );
}
