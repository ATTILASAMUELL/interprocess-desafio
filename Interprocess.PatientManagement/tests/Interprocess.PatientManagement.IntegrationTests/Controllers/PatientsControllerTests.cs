using System.Net;
using System.Text.Json;
using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.IntegrationTests.Fixtures;

namespace Interprocess.PatientManagement.IntegrationTests.Controllers;

public class PatientsControllerTests : IntegrationTestBase
{
    public PatientsControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    private static CreatePatientDto ValidCreateDto(string cpf, string name = "Integration Test Patient") =>
        new(name, DateOnly.Parse("1990-01-15"), cpf,
            Gender.Male, "12345-678", "São Paulo", "Centro", "Rua Principal", null, StatusType.Active);

    [Fact]
    public async Task CreatePatient_WithValidData_ShouldReturn201()
    {
        var response = await Client.PostAsync("/api/patients", ToJson(ValidCreateDto("529.982.247-25")));

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<PatientResponseDto>>(body, JsonOptions);

        result!.Success.Should().BeTrue();
        result.Data!.FullName.Should().Be("Integration Test Patient");
    }

    [Fact]
    public async Task GetById_WithExistingPatient_ShouldReturn200()
    {
        var createResponse = await Client.PostAsync("/api/patients", ToJson(ValidCreateDto("111.444.777-35")));
        var createBody = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ApiWrapper<PatientResponseDto>>(createBody, JsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await Client.GetAsync($"/api/patients/{created!.Data!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<PatientResponseDto>>(body, JsonOptions);
        result!.Data!.Id.Should().Be(created.Data.Id);
    }

    [Fact]
    public async Task GetAll_FilterByCpf_ShouldReturnMatchingPatients()
    {
        var cpf = "153.509.460-56";
        await Client.PostAsync("/api/patients", ToJson(ValidCreateDto(cpf)));

        var response = await Client.GetAsync($"/api/patients?cpf={cpf}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<IEnumerable<PatientResponseDto>>>(body, JsonOptions);
        result!.Data.Should().ContainSingle(p => p.Cpf == cpf);
    }

    [Fact]
    public async Task GetAll_FilterByName_ShouldReturnMatchingPatients()
    {
        var uniqueName = "UniqueNameXYZ_" + Guid.NewGuid().ToString("N")[..8];
        await Client.PostAsync("/api/patients", ToJson(ValidCreateDto("123.456.789-09", uniqueName)));

        var response = await Client.GetAsync($"/api/patients?fullName={Uri.EscapeDataString(uniqueName)}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<IEnumerable<PatientResponseDto>>>(body, JsonOptions);
        result!.Data.Should().ContainSingle(p => p.FullName == uniqueName);
    }

    [Fact]
    public async Task Inactivate_WithExistingPatient_ShouldReturn200()
    {
        var createResponse = await Client.PostAsync("/api/patients", ToJson(ValidCreateDto("987.654.321-00")));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ApiWrapper<PatientResponseDto>>(createBody, JsonOptions);

        var response = await Client.PatchAsync($"/api/patients/{created!.Data!.Id}/inactivate", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private record ApiWrapper<T>(bool Success, T? Data, string? Message);
}
