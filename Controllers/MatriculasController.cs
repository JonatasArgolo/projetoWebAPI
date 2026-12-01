using projetoWebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using projetoWebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Runtime.CompilerServices;

namespace projetoWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MatriculasController : ControllerBase
    {

        private readonly IMatriculaService _service;

        public MatriculasController(IMatriculaService service)
        {
            _service = service;
        }

        [HttpGet("meus-dados")]
        public async Task<ActionResult<UsuarioResponseDTO>> MeusDados()
        {
            var matriculaLogada = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(matriculaLogada))
                return Unauthorized();

            var usuario = await _service.BuscarPorMatriculaAsync(matriculaLogada);
            return usuario is null ? NotFound() : Ok(usuario);
        }

        [HttpGet]
        [Authorize(Roles = "Professor")]
        public async Task<ActionResult<List<UsuarioResponseDTO>>> ListarTodos() =>  
            Ok(await _service.ListarTodosAsync());
        

        [HttpGet("{numeroMatricula}")]
        public async Task<ActionResult<UsuarioResponseDTO>> BuscarPorMatricula(string numeroMatricula)
        {
            var usuario = await _service.BuscarPorMatriculaAsync(numeroMatricula);
            return usuario is null
            ? NotFound(new{status = 404, erro = "Matrícula não encontrada"})
            : Ok(usuario);
                
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<UsuarioResponseDTO>> Cadastrar([FromBody] CriarUsuarioDTO dto)
        {
            var criado =  await _service.CadastrarAsync(dto);
            return CreatedAtAction(nameof(BuscarPorMatricula),new { numeroMatricula = criado?.NumeroMatricula},criado);
        }

        [HttpPut("{numeroMatricula}")]
        [Authorize(Roles = "Professor")]
        public async Task<ActionResult<UsuarioResponseDTO>> Atualizar(string numeroMatricula, [FromBody] AtualizarUsuarioDTO dto)
        {
            var atualizado = await _service.AtualizarAsync(numeroMatricula, dto);
            return atualizado is null 
            ? NotFound(new {status = 404, erro = "Matrícula não encontrada"})
            : Ok(atualizado);
        }

        [HttpDelete("{numeroMatricula}")]
        [Authorize(Roles = "Professor")]
        public async Task<IActionResult> Remover(string numeroMatricula)
        {
            var removido = await _service.RemoverAsync(numeroMatricula);
            return removido 
                ? NoContent() 
                : NotFound(new { status = 404, erro = "Matrícula não encontrada"});
        }
    }
}
