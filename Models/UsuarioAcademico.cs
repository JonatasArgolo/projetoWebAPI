using System.ComponentModel.DataAnnotations;

namespace projetoWebAPI.Models;

public class UsuarioAcademico
{
    [Key]
    public string NumeroMatricula {get; set;} = string.Empty;
    public string Nome {get; set;} = string.Empty;
    public string Senha {get; set;} = string.Empty;
    public string Vinculo {get; set;} = string.Empty;
    public string Departamento {get; set;} = string.Empty;
    public List<string> Disciplinas {get; set;} = new();
}
