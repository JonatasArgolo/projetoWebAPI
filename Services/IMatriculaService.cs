using projetoWebAPI.DTOs;

namespace projetoWebAPI.Services;

public interface IMatriculaService
{
    Task<List<UsuarioResponseDTO>> ListarTodosAsync();
    Task<UsuarioResponseDTO?> BuscarPorMatriculaAsync(string numeroMatricula);
    Task<UsuarioResponseDTO?> CadastrarAsync(CriarUsuarioDTO dto);
    Task<UsuarioResponseDTO?> AtualizarAsync(string numeroMatricula, AtualizarUsuarioDTO dto);
    Task<bool> RemoverAsync(string numeroMatricula);
}
