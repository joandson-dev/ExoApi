
using Chapter.webApi.Models;
using Chapter.webApi.Services.Autenticacao;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.webApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly LoginService _loginService;

        public AutenticacaoController(LoginService loginService)
        {
            _loginService = loginService;
        }

        // POST: api/autenticacao/login
        [HttpPost("login")]
        public IActionResult Login(LoginRequest login)
        {
            if (login == null ||
                string.IsNullOrWhiteSpace(login.Email) ||
                string.IsNullOrWhiteSpace(login.Senha))
            {
                return BadRequest(new
                {
                    mensagem = "Informe o e-mail e a senha."
                });
            }

            LoginResponse resposta = _loginService.Autenticar(login);

            if (resposta == null)
            {
                return Unauthorized(new
                {
                    mensagem = "E-mail ou senha inválidos."
                });
            }

            return Ok(resposta);
        }
    }
}
