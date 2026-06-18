using FluentValidation;
using Interprocess.PatientManagement.Application.DTOs.Attendances;

namespace Interprocess.PatientManagement.Application.Validators.Attendances;

public class CreateAttendanceValidator : AbstractValidator<CreateAttendanceDto>
{
    public CreateAttendanceValidator()
    {
        RuleFor(x => x.PatientId)
            .NotEmpty().WithMessage("O paciente é obrigatório.");

        RuleFor(x => x.AttendanceDate)
            .NotEmpty().WithMessage("A data do atendimento é obrigatória.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("A descrição é obrigatória.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("O status informado é inválido.");
    }
}
