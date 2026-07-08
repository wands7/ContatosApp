using ContatosApp.Domain.Entities;
using Xunit;

namespace ContatosApp.Tests.Domain;

public class ContatoTests
{
    [Fact]
    public void Idade_Should_Be_Calculated_Correctly()
    {
        // Arrange
        var contato = new Contato
        {
            DataNascimento = new DateOnly(1990, 1, 1)
        };

        // Act
        var idade = contato.Idade;

        // Assert
        var expectedAge = DateTime.Today.Year - 1990;
        if (new DateOnly(1990, 1, 1) > DateOnly.FromDateTime(DateTime.Today.AddYears(-expectedAge)))
            expectedAge--;

        Assert.Equal(expectedAge, idade);
    }

    [Fact]
    public void Idade_Should_Be_Zero_For_Today_Birth()
    {
        // Arrange
        var contato = new Contato
        {
            DataNascimento = DateOnly.FromDateTime(DateTime.Today)
        };

        // Act
        var idade = contato.Idade;

        // Assert
        Assert.Equal(0, idade);
    }

    [Fact]
    public void Idade_Should_Not_Consider_Future_Birthday_This_Year()
    {
        // Arrange - Person born on December 31st (birthday not yet happened this year)
        var thisYear = DateTime.Today.Year;
        var contato = new Contato
        {
            DataNascimento = new DateOnly(thisYear - 25, 12, 31)
        };

        // Act
        var idade = contato.Idade;

        // Assert
        if (DateTime.Today < new DateTime(thisYear, 12, 31))
        {
            Assert.Equal(24, idade); // Birthday hasn't happened yet
        }
        else
        {
            Assert.Equal(25, idade); // Birthday already happened
        }
    }

    [Fact]
    public void New_Contato_Should_Have_IsActive_True_By_Default()
    {
        // Arrange & Act
        var contato = new Contato();

        // Assert
        Assert.True(contato.IsActive);
    }
}
