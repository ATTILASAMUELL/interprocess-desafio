using System.Net;
using System.Text.Json;
using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Attendances;
using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.IntegrationTests.Fixtures;

namespace Interprocess.PatientManagement.IntegrationTests.Controllers;

public class AttendancesControllerTests : IntegrationTestBase
{
    public AttendancesControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    private static CreatePatientDto ValidPatientDto(string cpf) =>
        new("Attendance Test Patient", DateOnly.Parse("1985-05-10"), cpf,
            Gender.Female, null, null, null, null, null, StatusType.Active);

    private async Task<Guid> CreateActivePatientAsync(string cpf)
    {
        var response = await Client.PostAsync("/api/patients", ToJson(ValidPatientDto(cpf)));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<PatientResponseDto>>(body, JsonOptions);
        return result!.Data!.Id;
    }

    [Fact]
    public async Task CreateAttendance_WithValidData_ShouldReturn201()
    {
        var patientId = await CreateActivePatientAsync("111.222.333-96");
        var dto = new CreateAttendanceDto(patientId, DateTime.UtcNow.AddHours(-2), "First consultation", StatusType.Active);

        var response = await Client.PostAsync("/api/attendances", ToJson(dto));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<AttendanceResponseDto>>(body, JsonOptions);
        result!.Data!.PatientId.Should().Be(patientId);
    }

    [Fact]
    public async Task GetById_WithExistingAttendance_ShouldReturn200()
    {
        var patientId = await CreateActivePatientAsync("444.555.666-19");
        var createResponse = await Client.PostAsync("/api/attendances",
            ToJson(new CreateAttendanceDto(patientId, DateTime.UtcNow.AddHours(-1), "Checkup", StatusType.Active)));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ApiWrapper<AttendanceResponseDto>>(createBody, JsonOptions);

        var response = await Client.GetAsync($"/api/attendances/{created!.Data!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<AttendanceResponseDto>>(body, JsonOptions);
        result!.Data!.Id.Should().Be(created.Data.Id);
    }

    [Fact]
    public async Task GetAll_FilterByPatient_ShouldReturnMatchingAttendances()
    {
        var patientId = await CreateActivePatientAsync("777.888.999-41");
        await Client.PostAsync("/api/attendances",
            ToJson(new CreateAttendanceDto(patientId, DateTime.UtcNow.AddHours(-3), "Routine", StatusType.Active)));

        var response = await Client.GetAsync($"/api/attendances?patientId={patientId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<IEnumerable<AttendanceResponseDto>>>(body, JsonOptions);
        result!.Data.Should().OnlyContain(a => a.PatientId == patientId);
    }

    [Fact]
    public async Task GetAll_FilterByPeriod_ShouldReturnMatchingAttendances()
    {
        var patientId = await CreateActivePatientAsync("321.654.987-91");
        var attendanceDate = DateTime.UtcNow.AddDays(-2);
        await Client.PostAsync("/api/attendances",
            ToJson(new CreateAttendanceDto(patientId, attendanceDate, "Old attendance", StatusType.Active)));

        var start = attendanceDate.AddHours(-1).ToString("o");
        var end = attendanceDate.AddHours(1).ToString("o");
        var response = await Client.GetAsync($"/api/attendances?startDate={Uri.EscapeDataString(start)}&endDate={Uri.EscapeDataString(end)}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<IEnumerable<AttendanceResponseDto>>>(body, JsonOptions);
        result!.Data.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Inactivate_WithExistingAttendance_ShouldReturn200()
    {
        var patientId = await CreateActivePatientAsync("159.753.468-43");
        var createResponse = await Client.PostAsync("/api/attendances",
            ToJson(new CreateAttendanceDto(patientId, DateTime.UtcNow.AddHours(-1), "To inactivate", StatusType.Active)));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ApiWrapper<AttendanceResponseDto>>(createBody, JsonOptions);

        var response = await Client.PatchAsync($"/api/attendances/{created!.Data!.Id}/inactivate", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private record ApiWrapper<T>(bool Success, T? Data, string? Message);
}
