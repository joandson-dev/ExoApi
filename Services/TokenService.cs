
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Chapter.webApi.Services.Autenticacao
{
    public class TokenService
    {
        public string GerarToken(int usuarioId, string email)
        {
            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    "CHAVE_DE_TESTE_EXOAPI_2026_TROCAR_POR_UMA_CHAVE_SEGURA"
                )
            );

            var credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new Claim(ClaimTypes.Email, email)
            };

            var token = new JwtSecurityToken(
                issuer: "ExoApi",
                audience: "ExoApi",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credenciais
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
