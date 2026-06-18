using FluentValidation;
using Interprocess.PatientManagement.Api.Models;
using Interprocess.PatientManagement.Application.DTOs.Patients;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interprocess.PatientManagement.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly IValidator<CreatePatientDto> _createValidator;
    private readonly IValidator<UpdatePatientDto> _updateValidator;

    public PatientsController(
        IPatientService patientService,
        IValidator<CreatePatientDto> createValidator,
        IValidator<UpdatePatientDto> updateValidator)
    {
        _patientService = patientService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [EndpointSummary("Listar pacientes")]
    [EndpointDescription("Retorna a lista de pacientes com filtros opcionais por nome, CPF e status.")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PatientResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? fullName,
        [FromQuery] string? cpf,
        [FromQuery] StatusType? status,
        CancellationToken cancellationToken)
    {
        var patients = await _patientService.GetAllAsync(fullName, cpf, status, cancellationToken);
        return Ok(ApiResponse<IEnumerable<PatientResponseDto>>.Ok(patients));
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Buscar paciente por ID")]
    [EndpointDescription("Retorna os dados de um paciente específico pelo seu identificador único.")]
    [ProducesResponseType(typeof(ApiResponse<PatientResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var patient = await _patientService.GetByIdAsync(id, cancellationToken);
        if (patient is null)
            return NotFound(ApiResponse.Fail($"Paciente com id {id} não encontrado."));

        return Ok(ApiResponse<PatientResponseDto>.Ok(patient));
    }

    [HttpPost]
    [EndpointSummary("Cadastrar paciente")]
    [EndpointDescription("Cadastra um novo paciente. O CPF deve ser válido e único no sistema.")]
    [ProducesResponseType(typeof(ApiResponse<PatientResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePatientDto dto, CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<PatientResponseDto>.Fail("Falha na validação.", validation.Errors.Select(e => e.ErrorMessage)));

        var patient = await _patientService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, ApiResponse<PatientResponseDto>.Ok(patient));
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Atualizar paciente")]
    [EndpointDescription("Atualiza os dados de um paciente existente.")]
    [ProducesResponseType(typeof(ApiResponse<PatientResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePatientDto dto, CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<PatientResponseDto>.Fail("Falha na validação.", validation.Errors.Select(e => e.ErrorMessage)));

        var patient = await _patientService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<PatientResponseDto>.Ok(patient));
    }

    [HttpPatch("{id:guid}/inactivate")]
    [EndpointSummary("Inativar paciente")]
    [EndpointDescription("Inativa um paciente (exclusão lógica). O registro não é removido do banco de dados.")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inactivate(Guid id, CancellationToken cancellationToken)
    {
        await _patientService.InactivateAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Paciente inativado com sucesso."));
    }
}
