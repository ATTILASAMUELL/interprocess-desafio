using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;

namespace Interprocess.PatientManagement.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<PatientResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);
        return patient is null ? null : MapToResponse(patient);
    }

    public async Task<IEnumerable<PatientResponseDto>> GetAllAsync(string? fullName, string? cpf, StatusType? status, CancellationToken cancellationToken = default)
    {
        var patients = await _patientRepository.GetAllAsync(fullName, cpf, status, cancellationToken);
        return patients.Select(MapToResponse);
    }

    public async Task<PatientResponseDto> CreateAsync(CreatePatientDto dto, CancellationToken cancellationToken = default)
    {
        var cpfExists = await _patientRepository.ExistsByCpfAsync(dto.Cpf, null, cancellationToken);
        if (cpfExists)
            throw new InvalidOperationException("Já existe um paciente cadastrado com este CPF.");

        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            BirthDate = dto.BirthDate,
            Cpf = dto.Cpf,
            Gender = dto.Gender,
            ZipCode = dto.ZipCode,
            City = dto.City,
            District = dto.District,
            Street = dto.Street,
            Complement = dto.Complement,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _patientRepository.AddAsync(patient, cancellationToken);
        return MapToResponse(patient);
    }

    public async Task<PatientResponseDto> UpdateAsync(Guid id, UpdatePatientDto dto, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Paciente com id {id} não encontrado.");

        var cpfExists = await _patientRepository.ExistsByCpfAsync(dto.Cpf, id, cancellationToken);
        if (cpfExists)
            throw new InvalidOperationException("Já existe um paciente cadastrado com este CPF.");

        patient.FullName = dto.FullName;
        patient.BirthDate = dto.BirthDate;
        patient.Cpf = dto.Cpf;
        patient.Gender = dto.Gender;
        patient.ZipCode = dto.ZipCode;
        patient.City = dto.City;
        patient.District = dto.District;
        patient.Street = dto.Street;
        patient.Complement = dto.Complement;
        patient.Status = dto.Status;
        patient.UpdatedAt = DateTime.UtcNow;

        await _patientRepository.UpdateAsync(patient, cancellationToken);
        return MapToResponse(patient);
    }

    public async Task InactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Paciente com id {id} não encontrado.");

        patient.Status = StatusType.Inactive;
        patient.UpdatedAt = DateTime.UtcNow;

        await _patientRepository.UpdateAsync(patient, cancellationToken);
    }

    private static PatientResponseDto MapToResponse(Patient patient) =>
        new(
            patient.Id,
            patient.FullName,
            patient.BirthDate,
            patient.Cpf,
            patient.Gender,
            patient.ZipCode,
            patient.City,
            patient.District,
            patient.Street,
            patient.Complement,
            patient.Status,
            patient.CreatedAt,
            patient.UpdatedAt
        );
}
