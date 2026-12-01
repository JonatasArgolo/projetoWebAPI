namespace projetoWebAPI.DTOs;

public class UsuarioResponseDTO
{
    public string NumeroMatricula { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Vinculo { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public List<string> Disciplinas { get; set; } = new();
}
