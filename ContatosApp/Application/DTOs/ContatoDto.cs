namespace ContatosApp.Application.DTOs;

public class ContatoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public int Idade { get; set; }
}
