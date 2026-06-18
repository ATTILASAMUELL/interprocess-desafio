using FluentValidation;
using Interprocess.PatientManagement.Api.Models;
using Interprocess.PatientManagement.Application.DTOs.Attendances;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interprocess.PatientManagement.Api.Controllers;

[ApiController]
[Route("api/attendances")]
[Authorize]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly IValidator<CreateAttendanceDto> _createValidator;
    private readonly IValidator<UpdateAttendanceDto> _updateValidator;

    public AttendancesController(
        IAttendanceService attendanceService,
        IValidator<CreateAttendanceDto> createValidator,
        IValidator<UpdateAttendanceDto> updateValidator)
    {
        _attendanceService = attendanceService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [EndpointSummary("Listar atendimentos")]
    [EndpointDescription("Retorna a lista de atendimentos com filtros opcionais por paciente, status e período.")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AttendanceResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? patientId,
        [FromQuery] StatusType? status,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var attendances = await _attendanceService.GetAllAsync(patientId, status, startDate, endDate, cancellationToken);
        return Ok(ApiResponse<IEnumerable<AttendanceResponseDto>>.Ok(attendances));
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Buscar atendimento por ID")]
    [EndpointDescription("Retorna os dados de um atendimento específico pelo seu identificador único.")]
    [ProducesResponseType(typeof(ApiResponse<AttendanceResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var attendance = await _attendanceService.GetByIdAsync(id, cancellationToken);
        if (attendance is null)
            return NotFound(ApiResponse.Fail($"Atendimento com id {id} não encontrado."));

        return Ok(ApiResponse<AttendanceResponseDto>.Ok(attendance));
    }

    [HttpPost]
    [EndpointSummary("Registrar atendimento")]
    [EndpointDescription("Registra um novo atendimento para um paciente ativo. A data não pode ser futura.")]
    [ProducesResponseType(typeof(ApiResponse<AttendanceResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAttendanceDto dto, CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<AttendanceResponseDto>.Fail("Falha na validação.", validation.Errors.Select(e => e.ErrorMessage)));

        var attendance = await _attendanceService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = attendance.Id }, ApiResponse<AttendanceResponseDto>.Ok(attendance));
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Atualizar atendimento")]
    [EndpointDescription("Atualiza os dados de um atendimento existente.")]
    [ProducesResponseType(typeof(ApiResponse<AttendanceResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAttendanceDto dto, CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<AttendanceResponseDto>.Fail("Falha na validação.", validation.Errors.Select(e => e.ErrorMessage)));

        var attendance = await _attendanceService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<AttendanceResponseDto>.Ok(attendance));
    }

    [HttpPatch("{id:guid}/inactivate")]
    [EndpointSummary("Inativar atendimento")]
    [EndpointDescription("Inativa um atendimento (exclusão lógica). O registro não é removido do banco de dados.")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inactivate(Guid id, CancellationToken cancellationToken)
    {
        await _attendanceService.InactivateAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Atendimento inativado com sucesso."));
    }
}
