using ContatosApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContatosApp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Contato> Contatos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contato>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.DataNascimento)
                .IsRequired();

            entity.Property(e => e.Sexo)
                .IsRequired()
                .HasMaxLength(1);

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.DataCriacao)
                .IsRequired();

            entity.Ignore(e => e.Idade);
        });
    }
}
