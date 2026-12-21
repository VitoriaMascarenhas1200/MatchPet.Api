using MatchPet.Api.Data;
using MatchPet.Api.DTOs;
using MatchPet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Controllers;

[ApiController, Authorize, Route("api/matches")]
public class MatchesController(AppDbContext db) : ControllerBase
{
    private static readonly string[] StatusValidos = ["aguardando_contato", "visita_agendada", "adocao_concluida"];

    // Regra de negócio: cada usuário pode ter no máximo 3 matches ao mesmo tempo.
    private const int LimiteMatches = 3;
    // O usuário vem sempre do token, nunca do que o front enviar.
    private long UsuarioId => long.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<IEnumerable<MatchDto>> Listar()
    {
        var lista = await db.Matches.AsNoTracking().Include(m => m.Pet).ThenInclude(p => p.Ong)
            .Where(m => m.UsuarioId == UsuarioId).OrderByDescending(m => m.DataMatch).ToListAsync();
        return lista.Select(m => new MatchDto(PetDto.De(m.Pet), m.Status,
            DateTime.SpecifyKind(m.DataMatch, DateTimeKind.Utc), m.Pet.Ong.Whatsapp));
    }

    [HttpPost("{petId:int}")]
    public async Task<IActionResult> Registrar(int petId)
    {
        var id = UsuarioId;
        if (!await db.Usuarios.AnyAsync(u => u.Id == id)) return Unauthorized();
        if (!await db.Pets.AnyAsync(p => p.Id == petId)) return NotFound(new { message = "Pet não encontrado." });
        if (!await db.Matches.AnyAsync(m => m.UsuarioId == id && m.PetId == petId))
        {
            if (await db.Matches.CountAsync(m => m.UsuarioId == id) >= LimiteMatches)
                return Conflict(new { message = $"Você já atingiu o limite de {LimiteMatches} matches. Desfaça um match para dar outro." });
            db.Matches.Add(new Match { UsuarioId = id, PetId = petId });
            await db.SaveChangesAsync();
        }
        if (!await db.Matches.AnyAsync(m => m.UsuarioId == id && m.PetId == petId))
        {
            db.Matches.Add(new Match { UsuarioId = id, PetId = petId });
            await db.SaveChangesAsync();
        }
        return NoContent();
    }

    // Atualiza o andamento do match: aguardando_contato, visita_agendada ou adocao_concluida.
    [HttpPut("{petId:int}")]
    public async Task<IActionResult> AtualizarStatus(int petId, AtualizarStatusDto dto)
    {
        if (!StatusValidos.Contains(dto.Status))
            return BadRequest(new { message = $"Status inválido. Use: {string.Join(", ", StatusValidos)}." });

        var id = UsuarioId;
        var match = await db.Matches.FirstOrDefaultAsync(m => m.UsuarioId == id && m.PetId == petId);
        if (match is null) return NotFound(new { message = "Match não encontrado." });

        match.Status = dto.Status;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Desfaz o match com um pet.
    [HttpDelete("{petId:int}")]
    public async Task<IActionResult> Remover(int petId)
    {
        var id = UsuarioId;
        var match = await db.Matches.FirstOrDefaultAsync(m => m.UsuarioId == id && m.PetId == petId);
        if (match is null) return NotFound(new { message = "Match não encontrado." });

        db.Matches.Remove(match);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
