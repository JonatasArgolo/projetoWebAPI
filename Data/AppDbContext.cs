using Microsoft.EntityFrameworkCore;
using projetoWebAPI.Models;

namespace projetoWebAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

    public DbSet<UsuarioAcademico> Usuarios => Set<UsuarioAcademico>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<InscricaoDisciplina> Inscricoes => Set<InscricaoDisciplina>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UsuarioAcademico>().HasData(
            new UsuarioAcademico
            {
                NumeroMatricula = "2026002",
                Nome = "Julia Nery",
                Senha = "1234",
                Vinculo = "Aluno",
                Departamento = "Ciência da Computação",
                Disciplinas = new List<string> { "Algoritmos", "Banco de Dados" }
            },
            new UsuarioAcademico
            {
                NumeroMatricula = "PROF101",
                Nome = "Carlos Souza",
                Senha = "12345",
                Vinculo = "Professor",
                Departamento = "Departamento de Exatas",
                Disciplinas = new List<string> { "Cálculo I", "Álgebra Linear" }
            }
        );
    }
}
