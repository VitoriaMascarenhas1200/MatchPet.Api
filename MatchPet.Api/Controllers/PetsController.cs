using MatchPet.Api.Data;
using MatchPet.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Controllers;

[ApiController, Route("api/pets")]
public class PetsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<PetDto>> Buscar(string? especie, string? porte, string? faixaEtaria, string? sexo, string? cidade)
    {
        var q = db.Pets.AsNoTracking().Include(p => p.Ong).AsQueryable();
        if (!string.IsNullOrEmpty(especie)) q = q.Where(p => p.Especie == especie);
        if (!string.IsNullOrEmpty(porte)) q = q.Where(p => p.Porte == porte);
        if (!string.IsNullOrEmpty(faixaEtaria)) q = q.Where(p => p.FaixaEtaria == faixaEtaria);
        if (!string.IsNullOrEmpty(sexo)) q = q.Where(p => p.Sexo == sexo);
        if (!string.IsNullOrEmpty(cidade)) q = q.Where(p => p.Cidade == cidade);
        return (await q.OrderByDescending(p => p.DataResgate).ToListAsync()).Select(PetDto.De);
    }

    [HttpGet("recentes")]
    public async Task<IEnumerable<PetDto>> Recentes() =>
        (await db.Pets.AsNoTracking().Include(p => p.Ong).OrderByDescending(p => p.DataResgate).Take(6).ToListAsync())
        .Select(PetDto.De);

    [HttpGet("cidades")]
    public async Task<List<string>> Cidades() =>
        await db.Pets.Select(p => p.Cidade).Distinct().OrderBy(c => c).ToListAsync();
}
