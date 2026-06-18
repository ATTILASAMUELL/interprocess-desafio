using System.Net;
using System.Text.Json;
using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Auth;
using Interprocess.PatientManagement.IntegrationTests.Fixtures;

namespace Interprocess.PatientManagement.IntegrationTests.Controllers;

public class AuthControllerTests : IntegrationTestBase
{
    public AuthControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        var response = await Client.PostAsync("/api/auth/login",
            ToJson(new LoginRequestDto("admin@test.com", "Admin@123")));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<LoginResponseDto>>(body, JsonOptions);

        result!.Success.Should().BeTrue();
        result.Data!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        var client = CreateUnauthenticatedClient();

        var response = await client.PostAsync("/api/auth/login",
            ToJson(new LoginRequestDto("admin@test.com", "wrongpassword")));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private record ApiWrapper<T>(bool Success, T? Data, string? Message);
}
