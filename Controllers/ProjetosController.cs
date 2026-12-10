
using Chapter.webApi.Models;
using Chapter.webApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Chapter.webApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoRepository _projetoRepository;

        public ProjetosController(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        // GET: api/projetos
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_projetoRepository.Listar());
        }

        // GET: api/projetos/1
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            Projeto projeto = _projetoRepository.BuscarPorId(id);

            if (projeto == null)
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return Ok(projeto);
        }

        // POST: api/projetos
        [HttpPost]
        public IActionResult Cadastrar(Projeto projeto)
        {
            if (projeto == null)
                return BadRequest(new { mensagem = "Dados inválidos." });

            _projetoRepository.Cadastrar(projeto);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = projeto.Id },
                projeto
            );
        }

        // PUT: api/projetos/1
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Projeto projeto)
        {
            if (projeto == null)
                return BadRequest(new { mensagem = "Dados inválidos." });

            bool atualizado = _projetoRepository.Atualizar(id, projeto);

            if (!atualizado)
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return NoContent();
        }

        // DELETE: api/projetos/1
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            bool deletado = _projetoRepository.Deletar(id);

            if (!deletado)
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return NoContent();
        }
    }
}
