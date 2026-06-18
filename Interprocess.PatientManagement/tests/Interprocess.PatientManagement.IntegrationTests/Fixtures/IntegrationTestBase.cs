using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Interprocess.PatientManagement.Application.DTOs.Auth;

namespace Interprocess.PatientManagement.IntegrationTests.Fixtures;

public abstract class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    protected readonly HttpClient Client;
    protected static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;

    protected IntegrationTestBase(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        Client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _factory.SeedAsync();
        await AuthenticateAsync(Client);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    protected HttpClient CreateUnauthenticatedClient() => _factory.CreateClient();

    private async Task AuthenticateAsync(HttpClient client)
    {
        var loginDto = new LoginRequestDto("admin@test.com", "Admin@123");
        var response = await client.PostAsync("/api/auth/login", ToJson(loginDto));
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiWrapper<LoginResponseDto>>(responseBody, JsonOptions);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result!.Data!.Token);
    }

    protected static StringContent ToJson<T>(T obj) =>
        new(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");

    private record ApiWrapper<T>(bool Success, T? Data, string? Message);
}
