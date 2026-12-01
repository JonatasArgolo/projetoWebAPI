namespace projetoWebAPI.Models;

public class InscricaoDisciplina
{
    public int Id {get; set;}
    public string AlunoMatricula {get; set;} = string.Empty;
    public string DisciplinaCodigo {get; set;} = string.Empty;
    public string ProfessorMatricula {get; set;} = string.Empty;
    public decimal? NotaFinal {get; set;}
    public int Faltas {get; set;}
    public string Status {get; set;} = "Cursando";
}
