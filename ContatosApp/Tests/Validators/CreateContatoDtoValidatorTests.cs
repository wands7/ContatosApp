using ContatosApp.Application.DTOs;
using ContatosApp.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ContatosApp.Tests.Validators;

public class CreateContatoDtoValidatorTests
{
    private readonly CreateContatoDtoValidator _validator;

    public CreateContatoDtoValidatorTests()
    {
        _validator = new CreateContatoDtoValidator();
    }

    [Fact]
    public void Validator_Should_Pass_With_Valid_Data()
    {
        var dto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "M"
        };

        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validator_Should_Fail_When_Nome_Is_Empty()
    {
        var dto = new CreateContatoDto
        {
            Nome = "",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "M"
        };

        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validator_Should_Fail_When_Age_Is_Under_18()
    {
        var dto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-17)),
            Sexo = "M"
        };

        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("Contato deve ser maior de idade (18 anos ou mais)");
    }

    [Fact]
    public void Validator_Should_Fail_When_DataNascimento_Is_Future()
    {
        var dto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Sexo = "M"
        };

        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("Data de nascimento não pode ser maior que a data de hoje");
    }

    [Theory]
    [InlineData("")]
    [InlineData("X")]
    [InlineData("Masculino")]
    public void Validator_Should_Fail_When_Sexo_Is_Invalid(string sexo)
    {
        var dto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = sexo
        };

        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Sexo);
    }

    [Theory]
    [InlineData("M")]
    [InlineData("F")]
    [InlineData("m")]
    [InlineData("f")]
    public void Validator_Should_Pass_When_Sexo_Is_Valid(string sexo)
    {
        var dto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = sexo
        };

        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Sexo);
    }
}
