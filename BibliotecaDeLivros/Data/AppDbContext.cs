using BibliotecaDeLivros.Models;
using BibliotecaDeLivros.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace BibliotecaDeLivros.Data
{
    public class AppDbContext : DbContext
    {
        internal IEnumerable categorias;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

    }

}