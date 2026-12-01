using System.ComponentModel.DataAnnotations;

namespace projetoWebAPI.Models;


public class Disciplina
{
    [Key]
    public string Codigo {get; set;} = string.Empty;
    public string Nome {get; set;} = string.Empty;
    public int CargaHoraria {get; set;}
}
