using projetoWebAPI.Models;

namespace projetoWebAPI.Services;

public interface ITokenService
{
    string GerarToken(UsuarioAcademico usuario);
}
