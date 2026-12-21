using System.Security.Claims;
using System.Text;
using MatchPet.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MatchPet.Api.Services;

public class TokenService(SymmetricSecurityKey chave, string? emailAdmin)
{
    public static SymmetricSecurityKey CriarChave(string segredo) => new(Encoding.UTF8.GetBytes(segredo));

    // O administrador é a conta cujo e-mail está em Admin:Email (appsettings ou variável de ambiente).
    public bool EhEmailAdmin(string email) =>
        !string.IsNullOrWhiteSpace(emailAdmin) && email.Trim().Equals(emailAdmin.Trim(), StringComparison.OrdinalIgnoreCase);

    public bool EhAdmin(Usuario u) => EhEmailAdmin(u.Email);

    public string Gerar(Usuario u) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(EhAdmin(u)
            ? [new Claim("sub", u.Id.ToString()), new Claim("role", "admin")]
            : [new Claim("sub", u.Id.ToString())]),
        Expires = DateTime.UtcNow.AddHours(8),
        SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
    });
}