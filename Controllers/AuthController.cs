using Microsoft.AspNetCore.Mvc;
using projetoWebAPI.DTOs;
using projetoWebAPI.Repositories;
using projetoWebAPI.Services;

namespace projetoWebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IMatriculaRepository _repository;
    private readonly ITokenService _tokenService;

    public AuthController(IMatriculaRepository repository, ITokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDTO>> Login([FromBody] LoginDTO dto)
    {
        var usuario = await _repository.BuscarPorMatriculaAsync(dto.NumeroMatricula);

        if(usuario is null || usuario.Senha != dto.Senha)
        {
            return Unauthorized(new {status = 401, erro = "Matrícula ou senha inválidos"});
        }

        var token = _tokenService.GerarToken(usuario);

        return Ok(new TokenResponseDTO
        {
            Token = token,
            NumeroMatricula = usuario.NumeroMatricula,
            Nome = usuario.Nome,
            Perfil = usuario.Vinculo
        });
    }
}
