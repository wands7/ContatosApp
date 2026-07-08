using ContatosApp.Application.DTOs;

namespace ContatosApp.Application.Interfaces;

public interface IContatoService
{
    Task<ContatoDto?> GetByIdAsync(int id);
    Task<IEnumerable<ContatoDto>> GetAllActiveAsync();
    Task<ContatoDto> CreateAsync(CreateContatoDto dto);
    Task<ContatoDto?> UpdateAsync(int id, UpdateContatoDto dto);
    Task<bool> DeactivateAsync(int id);
    Task<bool> DeleteAsync(int id);
}
