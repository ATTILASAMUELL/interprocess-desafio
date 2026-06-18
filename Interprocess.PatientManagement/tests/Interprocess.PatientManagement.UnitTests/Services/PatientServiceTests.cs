using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Application.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Moq;

namespace Interprocess.PatientManagement.UnitTests.Services;

public class PatientServiceTests
{
    private readonly Mock<IPatientRepository> _repositoryMock;
    private readonly PatientService _sut;

    public PatientServiceTests()
    {
        _repositoryMock = new Mock<IPatientRepository>();
        _sut = new PatientService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreatePatient()
    {
        var dto = new CreatePatientDto(
            "John Doe", DateOnly.Parse("1990-01-01"), "529.982.247-25",
            Gender.Male, null, null, null, null, null, StatusType.Active);

        _repositoryMock.Setup(r => r.ExistsByCpfAsync(dto.Cpf, null, default)).ReturnsAsync(false);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Patient>(), default)).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(dto);

        result.Should().NotBeNull();
        result.FullName.Should().Be("John Doe");
        result.Cpf.Should().Be("529.982.247-25");
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Patient>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateCpf_ShouldThrowInvalidOperationException()
    {
        var dto = new CreatePatientDto(
            "John Doe", DateOnly.Parse("1990-01-01"), "529.982.247-25",
            Gender.Male, null, null, null, null, null, StatusType.Active);

        _repositoryMock.Setup(r => r.ExistsByCpfAsync(dto.Cpf, null, default)).ReturnsAsync(true);

        var act = async () => await _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*CPF*");
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdatePatient()
    {
        var patientId = Guid.NewGuid();
        var existing = new Patient
        {
            Id = patientId, FullName = "Old Name", BirthDate = DateOnly.Parse("1990-01-01"),
            Cpf = "529.982.247-25", Gender = Gender.Male, Status = StatusType.Active,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        var dto = new UpdatePatientDto(
            "New Name", DateOnly.Parse("1990-01-01"), "529.982.247-25",
            Gender.Male, null, null, null, null, null, StatusType.Active);

        _repositoryMock.Setup(r => r.GetByIdAsync(patientId, default)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.ExistsByCpfAsync(dto.Cpf, patientId, default)).ReturnsAsync(false);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Patient>(), default)).Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(patientId, dto);

        result.FullName.Should().Be("New Name");
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Patient>(), default), Times.Once);
    }

    [Fact]
    public async Task InactivateAsync_WithExistingPatient_ShouldInactivate()
    {
        var patientId = Guid.NewGuid();
        var existing = new Patient
        {
            Id = patientId, FullName = "John Doe", BirthDate = DateOnly.Parse("1990-01-01"),
            Cpf = "529.982.247-25", Gender = Gender.Male, Status = StatusType.Active,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(patientId, default)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Patient>(), default)).Returns(Task.CompletedTask);

        await _sut.InactivateAsync(patientId);

        _repositoryMock.Verify(r => r.UpdateAsync(
            It.Is<Patient>(p => p.Status == StatusType.Inactive), default), Times.Once);
    }
}
