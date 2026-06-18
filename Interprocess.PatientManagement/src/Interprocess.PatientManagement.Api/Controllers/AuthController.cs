using FluentValidation;
using Interprocess.PatientManagement.Api.Models;
using Interprocess.PatientManagement.Application.DTOs.Auth;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Interprocess.PatientManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequestDto> _validator;

    public AuthController(IAuthService authService, IValidator<LoginRequestDto> validator)
    {
        _authService = authService;
        _validator = validator;
    }

    [HttpPost("login")]
    [EndpointSummary("Autenticar usuário")]
    [EndpointDescription("Autentica com e-mail e senha e retorna um token JWT.")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<LoginResponseDto>.Fail("Falha na validação.", validation.Errors.Select(e => e.ErrorMessage)));

        var result = await _authService.LoginAsync(dto, cancellationToken);
        return Ok(ApiResponse<LoginResponseDto>.Ok(result));
    }
}
