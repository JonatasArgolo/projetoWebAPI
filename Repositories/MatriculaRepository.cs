using Microsoft.EntityFrameworkCore;
using projetoWebAPI.Data;
using projetoWebAPI.Models;
namespace projetoWebAPI.Repositories;

public class MatriculaRepository : IMatriculaRepository
{
    private readonly AppDbContext _context;

    public MatriculaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UsuarioAcademico>> ListarTodosAsync() =>
        await _context.Usuarios.AsNoTracking().ToListAsync();

    public async Task<UsuarioAcademico?> BuscarPorMatriculaAsync(string numeroMatricula) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.NumeroMatricula.ToLower() == numeroMatricula.ToLower());
    
    public async Task AdicionarAsync(UsuarioAcademico usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(UsuarioAcademico usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(UsuarioAcademico usuario)
    {
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

}
