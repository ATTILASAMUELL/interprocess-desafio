using FluentValidation;
using Interprocess.PatientManagement.Application.DTOs.Patients;

namespace Interprocess.PatientManagement.Application.Validators.Patients;

public class CreatePatientValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("O nome completo é obrigatório.")
            .MaximumLength(200).WithMessage("O nome completo não pode ter mais de 200 caracteres.");

        RuleFor(x => x.BirthDate)
            .NotEmpty().WithMessage("A data de nascimento é obrigatória.")
            .LessThan(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("A data de nascimento deve ser no passado.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("O CPF é obrigatório.")
            .Must(CpfValidator.IsValid).WithMessage("O CPF informado é inválido.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("O gênero informado é inválido.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("O status informado é inválido.");
    }
}
