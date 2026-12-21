using MatchPet.Api.Data;
using MatchPet.Api.DTOs;
using MatchPet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Controllers;

// Área restrita: só o token do administrador (claim role = admin) acessa estas rotas.
[ApiController, Authorize(Roles = "admin"), Route("api/admin")]
public class AdminController(AppDbContext db) : ControllerBase
{
    private static readonly string[] StatusValidos = ["aguardando_contato", "visita_agendada", "adocao_concluida"];

    [HttpGet("resumo")]
    public async Task<IActionResult> Resumo() => Ok(new
    {
        usuarios = await db.Usuarios.CountAsync(),
        pets = await db.Pets.CountAsync(),
        ongs = await db.Ongs.CountAsync(),
        matches = await db.Matches.CountAsync(),
        aguardandoContato = await db.Matches.CountAsync(m => m.Status == "aguardando_contato")
    });

    [HttpGet("ongs")]
    public async Task<IEnumerable<OngDto>> Ongs() =>
        await db.Ongs.AsNoTracking().OrderBy(o => o.Nome).Select(o => new OngDto(o.Id, o.Nome)).ToListAsync();

    // ---------- Pets ----------
    [HttpGet("pets")]
    public async Task<IEnumerable<PetAdminDto>> ListarPets() =>
        (await db.Pets.AsNoTracking().OrderBy(p => p.Nome).ToListAsync()).Select(Para);

    [HttpPost("pets")]
    public async Task<IActionResult> CriarPet(PetAdminDto dto)
    {
        if (!await db.Ongs.AnyAsync(o => o.Id == dto.OngId))
            return BadRequest(new { message = "ONG não encontrada." });
        var pet = new Pet();
        Aplicar(pet, dto);
        db.Pets.Add(pet);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(ListarPets), Para(pet));
    }

    [HttpPut("pets/{id:int}")]
    public async Task<IActionResult> AtualizarPet(int id, PetAdminDto dto)
    {
        var pet = await db.Pets.FindAsync(id);
        if (pet is null) return NotFound(new { message = "Pet não encontrado." });
        if (!await db.Ongs.AnyAsync(o => o.Id == dto.OngId))
            return BadRequest(new { message = "ONG não encontrada." });
        Aplicar(pet, dto);
        await db.SaveChangesAsync();
        return Ok(Para(pet));
    }

    // Excluir um pet apaga também os matches feitos com ele (cascata no banco).
    [HttpDelete("pets/{id:int}")]
    public async Task<IActionResult> ExcluirPet(int id)
    {
        var pet = await db.Pets.FindAsync(id);
        if (pet is null) return NotFound(new { message = "Pet não encontrado." });
        db.Pets.Remove(pet);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- Matches ----------
    [HttpGet("matches")]
    public async Task<IEnumerable<MatchAdminDto>> ListarMatches()
    {
        var lista = await db.Matches.AsNoTracking().Include(m => m.Usuario).Include(m => m.Pet).ThenInclude(p => p.Ong)
            .OrderByDescending(m => m.DataMatch).ToListAsync();
        return lista.Select(m => new MatchAdminDto(m.Id, m.Usuario.Nome, m.Usuario.Email, m.PetId, m.Pet.Nome,
            m.Pet.Ong.Nome, m.Status, DateTime.SpecifyKind(m.DataMatch, DateTimeKind.Utc)));
    }

    [HttpPut("matches/{id:int}/status")]
    public async Task<IActionResult> AtualizarStatus(int id, AtualizarStatusDto dto)
    {
        if (!StatusValidos.Contains(dto.Status))
            return BadRequest(new { message = $"Status inválido. Use: {string.Join(", ", StatusValidos)}." });
        var match = await db.Matches.FindAsync(id);
        if (match is null) return NotFound(new { message = "Match não encontrado." });
        match.Status = dto.Status;
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static PetAdminDto Para(Pet p) => new(p.Id, p.Nome, p.Especie, p.Raca, p.Porte, p.FaixaEtaria,
        p.IdadeAnos, p.Sexo, p.Cidade, p.Estado, p.OngId, p.Foto, p.Descricao, p.Temperamento, p.Vacinado,
        p.Castrado, p.DataResgate);

    private static void Aplicar(Pet p, PetAdminDto d)
    {
        p.Nome = d.Nome.Trim(); p.Especie = d.Especie.Trim().ToLowerInvariant(); p.Raca = d.Raca.Trim();
        p.Porte = d.Porte.Trim().ToLowerInvariant(); p.FaixaEtaria = d.FaixaEtaria.Trim().ToLowerInvariant();
        p.IdadeAnos = d.IdadeAnos; p.Sexo = d.Sexo.Trim().ToLowerInvariant(); p.Cidade = d.Cidade.Trim();
        p.Estado = d.Estado.Trim().ToUpperInvariant(); p.OngId = d.OngId; p.Foto = d.Foto.Trim();
        p.Descricao = d.Descricao.Trim(); p.Temperamento = d.Temperamento?.Trim() ?? "";
        p.Vacinado = d.Vacinado; p.Castrado = d.Castrado; p.DataResgate = d.DataResgate;
    }
}