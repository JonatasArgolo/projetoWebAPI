using projetoWebAPI.Models;
namespace projetoWebAPI.Repositories;

public interface IMatriculaRepository
{
    Task<List<UsuarioAcademico>> ListarTodosAsync();
    Task<UsuarioAcademico?> BuscarPorMatriculaAsync(string numeroMatricula);
    Task AdicionarAsync(UsuarioAcademico usuario);
    Task AtualizarAsync(UsuarioAcademico usuario);
    Task RemoverAsync(UsuarioAcademico usuario);
}

