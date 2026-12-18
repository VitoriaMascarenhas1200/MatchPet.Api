using System.Security.Claims;
using System.Text;
using MatchPet.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MatchPet.Api.Services;

public class TokenService(SymmetricSecurityKey chave)
{
    public static SymmetricSecurityKey CriarChave(string segredo) => new(Encoding.UTF8.GetBytes(segredo));

    public string Gerar(Usuario u) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity([new Claim("sub", u.Id.ToString())]),
        Expires = DateTime.UtcNow.AddHours(8),
        SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
    });
}
