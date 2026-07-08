namespace ContatosApp.Application.DTOs;

public class UpdateContatoDto
{
    public string Nome { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public string Sexo { get; set; } = string.Empty;
}
