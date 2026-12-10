
using Chapter.webApi.Models;
using Microsoft.AspNetCore.Identity;

namespace Chapter.webApi.Services.Autenticacao
{
    public class PasswordService
    {
        private readonly PasswordHasher<Usuario> _hasher;

        public PasswordService()
        {
            _hasher = new PasswordHasher<Usuario>();
        }

        public string GerarHash(Usuario usuario, string senha)
        {
            return _hasher.HashPassword(usuario, senha);
        }

        public bool VerificarSenha(
            Usuario usuario,
            string senhaInformada)
        {
            var resultado = _hasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                senhaInformada
            );

            return resultado != PasswordVerificationResult.Failed;
        }
    }
}
