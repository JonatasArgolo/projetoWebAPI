using System.ComponentModel.DataAnnotations;

namespace projetoWebAPI.DTOs;

public class AtualizarUsuarioDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    public string Nome {get; set;} = string.Empty;

    [Required(ErrorMessage = "O vínculo é obrigatório.")]
    [RegularExpression("^(Aluno|Professor)$", ErrorMessage = "O vínculo deve ser 'Aluno' ou 'Professor'.")]
    public string Vinculo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O departamento é obrigatório.")]
    public string Departamento { get; set; } = string.Empty;
    public List<string> Disciplinas { get; set; } = new();
}
