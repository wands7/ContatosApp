namespace ContatosApp.Domain.Entities;

public class Contato
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public DateTime? DataAtualizacao { get; set; }

    public int Idade
    {
        get
        {
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var idade = hoje.Year - DataNascimento.Year;

            if (DataNascimento > hoje.AddYears(-idade))
                idade--;

            return idade;
        }
    }
}
