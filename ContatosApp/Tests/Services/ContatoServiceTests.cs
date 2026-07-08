using ContatosApp.Application.DTOs;
using ContatosApp.Application.Services;
using ContatosApp.Domain.Entities;
using ContatosApp.Domain.Interfaces;
using Moq;
using Xunit;

namespace ContatosApp.Tests.Services;

public class ContatoServiceTests
{
    private readonly Mock<IContatoRepository> _repositoryMock;
    private readonly ContatoService _service;

    public ContatoServiceTests()
    {
        _repositoryMock = new Mock<IContatoRepository>();
        _service = new ContatoService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_ContatoDto_When_Contato_Exists()
    {
        // Arrange
        var contato = new Contato
        {
            Id = 1,
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 5, 15),
            Sexo = "M",
            IsActive = true
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(contato);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("João Silva", result.Nome);
        Assert.Equal(new DateOnly(1990, 5, 15), result.DataNascimento);
        Assert.Equal("M", result.Sexo);
        Assert.True(result.Idade > 0);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Contato_Does_Not_Exist()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Contato?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllActiveAsync_Should_Return_All_Active_Contatos()
    {
        // Arrange
        var contatos = new List<Contato>
        {
            new Contato { Id = 1, Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M", IsActive = true },
            new Contato { Id = 2, Nome = "Maria Santos", DataNascimento = new DateOnly(1985, 6, 10), Sexo = "F", IsActive = true }
        };
        _repositoryMock.Setup(r => r.GetAllActiveAsync()).ReturnsAsync(contatos);

        // Act
        var result = await _service.GetAllActiveAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task CreateAsync_Should_Create_Contato_And_Return_Dto()
    {
        // Arrange
        var createDto = new CreateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "m"
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Contato>()))
            .ReturnsAsync((Contato c) => { c.Id = 1; return c; });

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("João Silva", result.Nome);
        Assert.Equal("M", result.Sexo); // Should be uppercase
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Contato>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Should_Update_Contato_When_Exists()
    {
        // Arrange
        var existingContato = new Contato
        {
            Id = 1,
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "M",
            IsActive = true
        };

        var updateDto = new UpdateContatoDto
        {
            Nome = "João Silva Updated",
            DataNascimento = new DateOnly(1991, 2, 2),
            Sexo = "m"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingContato);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Contato>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateAsync(1, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("João Silva Updated", result.Nome);
        Assert.Equal(new DateOnly(1991, 2, 2), result.DataNascimento);
        Assert.Equal("M", result.Sexo);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Contato>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Should_Return_Null_When_Contato_Does_Not_Exist()
    {
        // Arrange
        var updateDto = new UpdateContatoDto
        {
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "M"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Contato?)null);

        // Act
        var result = await _service.UpdateAsync(999, updateDto);

        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Contato>()), Times.Never);
    }

    [Fact]
    public async Task DeactivateAsync_Should_Deactivate_Contato_When_Exists()
    {
        // Arrange
        var contato = new Contato
        {
            Id = 1,
            Nome = "João Silva",
            DataNascimento = new DateOnly(1990, 1, 1),
            Sexo = "M",
            IsActive = true
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(contato);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Contato>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeactivateAsync(1);

        // Assert
        Assert.True(result);
        Assert.False(contato.IsActive);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Contato>()), Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_Should_Return_False_When_Contato_Does_Not_Exist()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Contato?)null);

        // Act
        var result = await _service.DeactivateAsync(999);

        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Contato>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_Should_Delete_Contato_When_Exists()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Return_False_When_Contato_Does_Not_Exist()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }
}
