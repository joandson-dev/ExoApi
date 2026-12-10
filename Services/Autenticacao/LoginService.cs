
using Chapter.webApi.Contexts;
using Chapter.webApi.Models;
using System.Linq;

namespace Chapter.webApi.Services.Autenticacao
{
    public class LoginService
    {
        private readonly ChapterContext _context;
        private readonly TokenService _tokenService;
        private readonly PasswordService _passwordService;

        public LoginService(
            ChapterContext context,
            TokenService tokenService,
            PasswordService passwordService)
        {
            _context = context;
            _tokenService = tokenService;
            _passwordService = passwordService;
        }

        public LoginResponse Autenticar(LoginRequest login)
        {
            Usuario usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == login.Email);

            if (usuario == null)
                return null;

            bool senhaValida = _passwordService.VerificarSenha(
                usuario,
                login.Senha
            );

            if (!senhaValida)
                return null;

            return new LoginResponse
            {
                Token = _tokenService.GerarToken(
                    usuario.Id,
                    usuario.Email
                ),
                Tipo = "Bearer",
                Expiracao = System.DateTime.UtcNow.AddHours(2)
            };
        }
    }
}
