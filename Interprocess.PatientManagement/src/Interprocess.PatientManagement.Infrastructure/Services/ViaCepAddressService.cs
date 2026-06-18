using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Interprocess.PatientManagement.Application.DTOs.Address;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Interprocess.PatientManagement.Infrastructure.Services;

public class ViaCepAddressService : IAddressService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ViaCepAddressService> _logger;

    public ViaCepAddressService(HttpClient httpClient, ILogger<ViaCepAddressService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<AddressDto?> GetByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default)
    {
        var cleanZip = Regex.Replace(zipCode, @"\D", "");
        if (cleanZip.Length != 8) return null;

        try
        {
            var response = await _httpClient.GetFromJsonAsync<ViaCepResponse>(
                $"ws/{cleanZip}/json/",
                cancellationToken);

            if (response is null || response.Erro == true) return null;

            return new AddressDto(
                ZipCode: response.Cep ?? zipCode,
                Street: response.Logradouro ?? string.Empty,
                District: response.Bairro ?? string.Empty,
                City: response.Localidade ?? string.Empty,
                State: response.Uf ?? string.Empty
            );
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao consultar o ViaCEP para o CEP {ZipCode}", zipCode);
            return null;
        }
    }

    private record ViaCepResponse(
        [property: JsonPropertyName("cep")] string? Cep,
        [property: JsonPropertyName("logradouro")] string? Logradouro,
        [property: JsonPropertyName("bairro")] string? Bairro,
        [property: JsonPropertyName("localidade")] string? Localidade,
        [property: JsonPropertyName("uf")] string? Uf,
        [property: JsonPropertyName("erro")] bool? Erro
    );
}
