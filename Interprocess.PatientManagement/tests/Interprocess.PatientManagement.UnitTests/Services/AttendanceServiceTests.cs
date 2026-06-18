using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Attendances;
using Interprocess.PatientManagement.Application.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Moq;

namespace Interprocess.PatientManagement.UnitTests.Services;

public class AttendanceServiceTests
{
    private readonly Mock<IAttendanceRepository> _attendanceRepoMock;
    private readonly Mock<IPatientRepository> _patientRepoMock;
    private readonly AttendanceService _sut;

    public AttendanceServiceTests()
    {
        _attendanceRepoMock = new Mock<IAttendanceRepository>();
        _patientRepoMock = new Mock<IPatientRepository>();
        _sut = new AttendanceService(_attendanceRepoMock.Object, _patientRepoMock.Object);
    }

    private static Patient ActivePatient(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(), FullName = "John Doe", BirthDate = DateOnly.Parse("1990-01-01"),
        Cpf = "529.982.247-25", Gender = Gender.Male, Status = StatusType.Active,
        CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateAttendance()
    {
        var patient = ActivePatient();
        var dto = new CreateAttendanceDto(patient.Id, DateTime.UtcNow.AddHours(-1), "Description", StatusType.Active);

        _patientRepoMock.Setup(r => r.GetByIdAsync(patient.Id, default)).ReturnsAsync(patient);
        _attendanceRepoMock.Setup(r => r.AddAsync(It.IsAny<Attendance>(), default)).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(dto);

        result.Should().NotBeNull();
        result.PatientId.Should().Be(patient.Id);
        _attendanceRepoMock.Verify(r => r.AddAsync(It.IsAny<Attendance>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithFutureDate_ShouldThrowInvalidOperationException()
    {
        var patient = ActivePatient();
        var dto = new CreateAttendanceDto(patient.Id, DateTime.UtcNow.AddDays(1), "Description", StatusType.Active);

        _patientRepoMock.Setup(r => r.GetByIdAsync(patient.Id, default)).ReturnsAsync(patient);

        var act = async () => await _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*future*");
    }

    [Fact]
    public async Task CreateAsync_WithInactivePatient_ShouldThrowInvalidOperationException()
    {
        var patient = ActivePatient();
        patient.Status = StatusType.Inactive;
        var dto = new CreateAttendanceDto(patient.Id, DateTime.UtcNow.AddHours(-1), "Description", StatusType.Active);

        _patientRepoMock.Setup(r => r.GetByIdAsync(patient.Id, default)).ReturnsAsync(patient);

        var act = async () => await _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*active*");
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateAttendance()
    {
        var patient = ActivePatient();
        var attendanceId = Guid.NewGuid();
        var existing = new Attendance
        {
            Id = attendanceId, PatientId = patient.Id, AttendanceDate = DateTime.UtcNow.AddDays(-1),
            Description = "Old", Status = StatusType.Active, Patient = patient,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        var dto = new UpdateAttendanceDto(patient.Id, DateTime.UtcNow.AddHours(-2), "Updated", StatusType.Active);

        _attendanceRepoMock.Setup(r => r.GetByIdAsync(attendanceId, default)).ReturnsAsync(existing);
        _patientRepoMock.Setup(r => r.GetByIdAsync(patient.Id, default)).ReturnsAsync(patient);
        _attendanceRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Attendance>(), default)).Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(attendanceId, dto);

        result.Description.Should().Be("Updated");
        _attendanceRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Attendance>(), default), Times.Once);
    }

    [Fact]
    public async Task InactivateAsync_WithExistingAttendance_ShouldInactivate()
    {
        var patient = ActivePatient();
        var attendanceId = Guid.NewGuid();
        var existing = new Attendance
        {
            Id = attendanceId, PatientId = patient.Id, AttendanceDate = DateTime.UtcNow.AddDays(-1),
            Description = "Test", Status = StatusType.Active, Patient = patient,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };

        _attendanceRepoMock.Setup(r => r.GetByIdAsync(attendanceId, default)).ReturnsAsync(existing);
        _attendanceRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Attendance>(), default)).Returns(Task.CompletedTask);

        await _sut.InactivateAsync(attendanceId);

        _attendanceRepoMock.Verify(r => r.UpdateAsync(
            It.Is<Attendance>(a => a.Status == StatusType.Inactive), default), Times.Once);
    }
}
