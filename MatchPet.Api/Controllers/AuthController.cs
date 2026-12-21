using MatchPet.Api.Data;
using MatchPet.Api.DTOs;
using MatchPet.Api.Models;
using MatchPet.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AppDbContext db, TokenService tokens) : ControllerBase
{
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(CadastroDto dto)
    {
        if (!dto.AceitouTermos || !dto.AceitouLGPD)
            return BadRequest(new { message = "É necessário aceitar os Termos de Uso e a Política de Privacidade (LGPD)." });

        var email = dto.Email.Trim().ToLowerInvariant();
        if (tokens.EhEmailAdmin(email))
            return Conflict(new { message = "Este e-mail é reservado." });
        if (await db.Usuarios.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Já existe uma conta cadastrada com este e-mail." });

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(), Email = email, SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            AceitouTermos = true, AceitouLGPD = true
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return Ok(Resposta(usuario));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            return Unauthorized(new { message = "E-mail ou senha inválidos." });
        return Ok(Resposta(usuario));
    }

    private UsuarioDto Resposta(Usuario u) =>
        new(u.Id, u.Nome, u.Email, u.AceitouTermos, u.AceitouLGPD, u.CriadoEm, tokens.Gerar(u), tokens.EhAdmin(u) ? "admin" : "usuario");
}
