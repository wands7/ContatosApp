using ContatosApp.Application.DTOs;
using FluentValidation;

namespace ContatosApp.Application.Validators;

public class UpdateContatoDtoValidator : AbstractValidator<UpdateContatoDto>
{
    public UpdateContatoDtoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.DataNascimento)
            .NotEmpty().WithMessage("Data de nascimento é obrigatória")
            .LessThan(DateOnly.FromDateTime(DateTime.Today)).WithMessage("Data de nascimento não pode ser maior que a data de hoje")
            .Must(BeValidAge).WithMessage("Contato deve ser maior de idade (18 anos ou mais)");

        RuleFor(x => x.Sexo)
            .NotEmpty().WithMessage("Sexo é obrigatório")
            .Must(BeValidSexo).WithMessage("Sexo deve ser 'M' ou 'F'");
    }

    private bool BeValidAge(DateOnly dataNascimento)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento > hoje.AddYears(-idade))
            idade--;

        return idade >= 18;
    }

    private bool BeValidSexo(string sexo)
    {
        return sexo.ToUpper() == "M" || sexo.ToUpper() == "F";
    }
}
