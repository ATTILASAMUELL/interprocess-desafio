using Interprocess.PatientManagement.Api.Models;
using Interprocess.PatientManagement.Application.DTOs.Address;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interprocess.PatientManagement.Api.Controllers;

[ApiController]
[Route("api/address")]
[Authorize]
public class AddressController : ControllerBase
{
    private readonly IAddressService _addressService;

    public AddressController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet("{zipCode}")]
    [EndpointSummary("Buscar endereço por CEP")]
    [EndpointDescription("Consulta os dados de endereço a partir de um CEP. O provedor atual é o ViaCEP.")]
    [ProducesResponseType(typeof(ApiResponse<AddressDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByZipCode(string zipCode, CancellationToken cancellationToken)
    {
        var address = await _addressService.GetByZipCodeAsync(zipCode, cancellationToken);
        if (address is null)
            return NotFound(ApiResponse.Fail($"CEP {zipCode} não encontrado."));

        return Ok(ApiResponse<AddressDto>.Ok(address));
    }
}
