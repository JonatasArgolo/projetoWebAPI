using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using projetoWebAPI.Models;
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
    private readonly IPasswordHasher<UsuarioAcademico> _passwordHasher;

    public AuthController(
        IMatriculaRepository repository,
        ITokenService tokenService,
        IPasswordHasher<UsuarioAcademico> passwordHasher)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDTO>> Login([FromBody] LoginDTO dto)
    {
        var usuario = await _repository.BuscarPorMatriculaAsync(dto.NumeroMatricula);

        if(usuario is null)
        {
            return Unauthorized(new {status = 401, erro = "Matrícula ou senha inválidos"});
        }

        PasswordVerificationResult verificacao;
        try
        {
            verificacao = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha);
        }
        catch (FormatException)
        {
            verificacao = usuario.Senha == dto.Senha
                ? PasswordVerificationResult.Success
                : PasswordVerificationResult.Failed;
        }

        if (verificacao == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new {status = 401, erro = "Matrícula ou senha inválidos"});
        }

        if (verificacao == PasswordVerificationResult.SuccessRehashNeeded || !usuario.Senha.StartsWith("AQAAAA"))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, dto.Senha);
            await _repository.AtualizarAsync(usuario);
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
