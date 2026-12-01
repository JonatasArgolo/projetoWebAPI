using System.ComponentModel.DataAnnotations;

namespace projetoWebAPI.DTOs;

public class CriarUsuarioDTO
{

    [Required(ErrorMessage = "o número da matrícula é obrigatório")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "A matrícula deve ter 3 e 20 caracteres.")]
    public string NumeroMatricula { get; set;} = string.Empty;

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome {get; set;} = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(4, ErrorMessage = "A senha deve ter no mínimo 4 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "O vínculo é obritaório (Aluno/Professor).")]
    [RegularExpression("^(Aluno|Professor)$", ErrorMessage = "O vínculo deve ser 'Aluno' ou 'Professor'." )]
    public string Vinculo {get; set;} = string.Empty;

    [Required(ErrorMessage ="O departamento ou curso é obrigatório.")]
    public string Departamento {get; set;} = string.Empty;
    public List<string> Disciplinas {get; set;} = new();
}
