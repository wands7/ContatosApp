using ContatosApp.Domain.Entities;

namespace ContatosApp.Domain.Interfaces;

public interface IContatoRepository
{
    Task<Contato?> GetByIdAsync(int id);
    Task<IEnumerable<Contato>> GetAllActiveAsync();
    Task<Contato> AddAsync(Contato contato);
    Task UpdateAsync(Contato contato);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
