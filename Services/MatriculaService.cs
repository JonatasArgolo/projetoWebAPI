using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using projetoWebAPI.Data;
using projetoWebAPI.DTOs;
using projetoWebAPI.Models;
using projetoWebAPI.Repositories;
using Microsoft.AspNetCore.Identity;

namespace projetoWebAPI.Services;

public class MatriculaService : IMatriculaService
{
    private readonly IMatriculaRepository _repository;
    private readonly IPasswordHasher<UsuarioAcademico> _passwordHasher;

    public MatriculaService(
        IMatriculaRepository repository,
        IPasswordHasher<UsuarioAcademico> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }
    

    public async Task<List<UsuarioResponseDTO>> ListarTodosAsync()
    {
        var usuarios = await _repository.ListarTodosAsync();
        return usuarios.Select(ConverterParaDTO).ToList();
    }
       

    public async Task<UsuarioResponseDTO?> BuscarPorMatriculaAsync(string numeroMatricula)
    {
        var usuarios = await _repository.BuscarPorMatriculaAsync(numeroMatricula);
        return usuarios is null ? null : ConverterParaDTO(usuarios);
    }
    
    public async Task<UsuarioResponseDTO?> CadastrarAsync(CriarUsuarioDTO dto)
    {
        var existente = await _repository.BuscarPorMatriculaAsync(dto.NumeroMatricula);
        if(existente is not null)
            throw new InvalidOperationException($"A matrícula '{dto.NumeroMatricula}' já está cadastrada");

        var novoUsuario = new UsuarioAcademico
        {
            NumeroMatricula = dto.NumeroMatricula,
            Nome = dto.Nome,
            Vinculo = dto.Vinculo,
            Departamento = dto.Departamento,
            Disciplinas = dto.Disciplinas
        };
        novoUsuario.Senha = _passwordHasher.HashPassword(novoUsuario, dto.Senha);

        await _repository.AdicionarAsync(novoUsuario);
        return ConverterParaDTO(novoUsuario);
    }

    public async Task<UsuarioResponseDTO?> AtualizarAsync(string numeroMatricula, AtualizarUsuarioDTO dto)
    {
        var usuario = await _repository.BuscarPorMatriculaAsync(numeroMatricula);
        if (usuario is null) return null;

        usuario.Nome = dto.Nome;
        usuario.Vinculo = dto.Vinculo;
        usuario.Departamento = dto.Departamento;
        usuario.Disciplinas = dto.Disciplinas;

        await _repository.AtualizarAsync(usuario);
        return ConverterParaDTO(usuario);
    }

    public async Task<bool> RemoverAsync(string numeroMatricula)
    {
        var usuario = await _repository.BuscarPorMatriculaAsync(numeroMatricula);
        if(usuario is null) return false;

        
        await _repository.RemoverAsync(usuario);
        return true;
    }

    private static UsuarioResponseDTO ConverterParaDTO(UsuarioAcademico u) => new()
    {
        NumeroMatricula = u.NumeroMatricula,
        Nome = u.Nome,
        Vinculo = u.Vinculo,
        Departamento = u.Departamento,
        Disciplinas = u.Disciplinas


    };

}
