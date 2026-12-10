
using Chapter.webApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.webApi.Contexts
{
    public class ChapterContext : DbContext
    {
        public ChapterContext(
            DbContextOptions<ChapterContext> options
        ) : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }

        public DbSet<Projeto> Projetos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
