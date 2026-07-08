using ContatosApp.Domain.Entities;
using ContatosApp.Domain.Interfaces;
using ContatosApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContatosApp.Infrastructure.Repositories;

public class ContatoRepository : IContatoRepository
{
    private readonly AppDbContext _context;

    public ContatoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Contato?> GetByIdAsync(int id)
    {
        return await _context.Contatos
            .Where(c => c.Id == id && c.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Contato>> GetAllActiveAsync()
    {
        return await _context.Contatos
            .Where(c => c.IsActive)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Contato> AddAsync(Contato contato)
    {
        _context.Contatos.Add(contato);
        await _context.SaveChangesAsync();
        return contato;
    }

    public async Task UpdateAsync(Contato contato)
    {
        contato.DataAtualizacao = DateTime.Now;
        _context.Contatos.Update(contato);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var contato = await _context.Contatos.FindAsync(id);
        if (contato != null)
        {
            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Contatos
            .AnyAsync(c => c.Id == id && c.IsActive);
    }
}
