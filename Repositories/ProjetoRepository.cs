
using Chapter.webApi.Contexts;
using Chapter.webApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Chapter.webApi.Repositories
{
    public class ProjetoRepository
    {
        private readonly ChapterContext _context;

        public ProjetoRepository(ChapterContext context)
        {
            _context = context;
        }

        // Consultar todos os projetos
        public List<Projeto> Listar()
        {
            return _context.Projetos.ToList();
        }

        // Consultar projeto pelo ID
        public Projeto BuscarPorId(int id)
        {
            return _context.Projetos.Find(id);
        }

        // Cadastrar projeto
        public void Cadastrar(Projeto projeto)
        {
            projeto.DataCriacao = System.DateTime.Now;
            _context.Projetos.Add(projeto);
            _context.SaveChanges();
        }

        // Atualizar projeto
        public bool Atualizar(int id, Projeto projeto)
        {
            Projeto projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                return false;

            projetoBuscado.Nome = projeto.Nome;
            projetoBuscado.Descricao = projeto.Descricao;
            projetoBuscado.Status = projeto.Status;

            _context.SaveChanges();

            return true;
        }

        // Excluir projeto
        public bool Deletar(int id)
        {
            Projeto projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                return false;

            _context.Projetos.Remove(projetoBuscado);
            _context.SaveChanges();

            return true;
        }
    }
}
