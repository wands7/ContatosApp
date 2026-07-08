using ContatosApp.Application.DTOs;
using ContatosApp.Application.Interfaces;
using ContatosApp.Domain.Entities;
using ContatosApp.Domain.Interfaces;

namespace ContatosApp.Application.Services;

public class ContatoService : IContatoService
{
    private readonly IContatoRepository _repository;

    public ContatoService(IContatoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ContatoDto?> GetByIdAsync(int id)
    {
        var contato = await _repository.GetByIdAsync(id);

        if (contato == null)
            return null;

        return MapToDto(contato);
    }

    public async Task<IEnumerable<ContatoDto>> GetAllActiveAsync()
    {
        var contatos = await _repository.GetAllActiveAsync();
        return contatos.Select(MapToDto);
    }

    public async Task<ContatoDto> CreateAsync(CreateContatoDto dto)
    {
        var contato = new Contato
        {
            Nome = dto.Nome,
            DataNascimento = dto.DataNascimento,
            Sexo = dto.Sexo.ToUpper(),
            IsActive = true,
            DataCriacao = DateTime.Now
        };

        var created = await _repository.AddAsync(contato);
        return MapToDto(created);
    }

    public async Task<ContatoDto?> UpdateAsync(int id, UpdateContatoDto dto)
    {
        var contato = await _repository.GetByIdAsync(id);

        if (contato == null)
            return null;

        contato.Nome = dto.Nome;
        contato.DataNascimento = dto.DataNascimento;
        contato.Sexo = dto.Sexo.ToUpper();

        await _repository.UpdateAsync(contato);
        return MapToDto(contato);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var contato = await _repository.GetByIdAsync(id);

        if (contato == null)
            return false;

        contato.IsActive = false;
        await _repository.UpdateAsync(contato);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var exists = await _repository.ExistsAsync(id);

        if (!exists)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    private static ContatoDto MapToDto(Contato contato)
    {
        return new ContatoDto
        {
            Id = contato.Id,
            Nome = contato.Nome,
            DataNascimento = contato.DataNascimento,
            Sexo = contato.Sexo,
            Idade = contato.Idade
        };
    }
}
