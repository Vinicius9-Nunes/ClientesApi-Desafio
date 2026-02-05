using ClientesApi.DTOs;
using FluentValidation;
using FluentValidation.Results;

namespace ClientesApi.Validators;

public class CriarClienteRequestValidator : AbstractValidator<CriarClienteRequest>
{
    protected override bool PreValidate(ValidationContext<CriarClienteRequest> context, ValidationResult result)
    {
        if (context.InstanceToValidate is null)
        {
            result.Errors.Add(new ValidationFailure("", "O objeto ProcessarFacetecRequisicao não pode ser nulo."));
            return false;
        }
        return true;
    }
    public CriarClienteRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome e obrigatorio.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O email e obrigatorio.")
            .EmailAddress().WithMessage("O email informado não e valido.");
    }
}
