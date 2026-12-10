
using Chapter.webApi.Contexts;
using Chapter.webApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Chapter.webApi.Repositories
{
    public class LivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public List<Livro> Listar()
        {
            return _context.Livros.ToList();
        }

        public Livro BuscaPorId(int id)
        {
            return _context.Livros.Find(id);
        }

        public void Cadastrar(Livro livro)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
        }

        public bool Atualizar(int id, Livro livro)
        {
            Livro livroBuscado = _context.Livros.Find(id);

            if (livroBuscado == null)
                return false;

            livroBuscado.Titulo = livro.Titulo;
            livroBuscado.QuantidadePaginas = livro.QuantidadePaginas;
            livroBuscado.Disponivel = livro.Disponivel;

            _context.SaveChanges();

            return true;
        }

        public bool Deletar(int id)
        {
            Livro livroBuscado = _context.Livros.Find(id);

            if (livroBuscado == null)
                return false;

            _context.Livros.Remove(livroBuscado);
            _context.SaveChanges();

            return true;
        }
    }
}
