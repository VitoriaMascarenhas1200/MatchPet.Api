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
        if (!await db.Pets.AnyAsync(p => p.Id == petId)) return NotFound(new { message = "Pet não encontrado." });
        var id = UsuarioId;
        if (!await db.Matches.AnyAsync(m => m.UsuarioId == id && m.PetId == petId))
        {
            db.Matches.Add(new Match { UsuarioId = id, PetId = petId });
            await db.SaveChangesAsync();
        }
        return NoContent();
    }
}
