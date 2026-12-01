using System.ComponentModel.DataAnnotations;

namespace projetoWebAPI.DTOs;

public class LoginDTO
{   
    [Required(ErrorMessage = "Matrícula é obrigatória.")]
    public string NumeroMatricula {get; set;} = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha {get; set;} = string.Empty;
}
