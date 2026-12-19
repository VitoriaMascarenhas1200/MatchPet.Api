using MatchPet.Api.Data;
using MatchPet.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Controllers;

[ApiController, Authorize, Route("api/usuarios")]
public class UsuariosController(AppDbContext db) : ControllerBase
{
    // O usuário vem sempre do token: cada pessoa só mexe na própria conta.
    private long UsuarioId => long.Parse(User.FindFirst("sub")!.Value);

    [HttpGet("me")]
    public async Task<IActionResult> Perfil()
    {
        var u = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Id == UsuarioId);
        return u is null ? Unauthorized() : Ok(new { u.Id, u.Nome, u.Email, u.CriadoEm });
    }

    [HttpPut("me")]
    public async Task<IActionResult> Atualizar(AtualizarUsuarioDto dto)
    {
        var u = await db.Usuarios.FindAsync(UsuarioId);
        if (u is null) return Unauthorized();

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(x => x.Email == email && x.Id != u.Id))
            return Conflict(new { message = "Já existe uma conta cadastrada com este e-mail." });

        u.Nome = dto.Nome.Trim();
        u.Email = email;
        await db.SaveChangesAsync();
        return Ok(new { u.Id, u.Nome, u.Email, u.CriadoEm });
    }

    [HttpPut("me/senha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaDto dto)
    {
        var u = await db.Usuarios.FindAsync(UsuarioId);
        if (u is null) return Unauthorized();
        if (!BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, u.SenhaHash))
            return BadRequest(new { message = "A senha atual está incorreta." });

        u.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("me")]
    public async Task<IActionResult> Excluir(ConfirmarSenhaDto dto)
    {
        var u = await db.Usuarios.FindAsync(UsuarioId);
        if (u is null) return Unauthorized();
        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, u.SenhaHash))
            return BadRequest(new { message = "Senha incorreta. A conta não foi excluída." });

        db.Usuarios.Remove(u);
        await db.SaveChangesAsync();
        return NoContent();
    }
}