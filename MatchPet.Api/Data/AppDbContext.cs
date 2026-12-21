using System.Text.Json;
using MatchPet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MatchPet.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Ong> Ongs => Set<Ong>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Usuario>().Property(u => u.Email).HasMaxLength(150);
        b.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Match>().HasIndex(m => new { m.UsuarioId, m.PetId }).IsUnique();
    }
}

public static class Seed
{
    private record PetSeed(string Nome, string Especie, string Raca, string Porte, string FaixaEtaria, int IdadeAnos,
        string Sexo, string Cidade, string Estado, string Ong, string Foto, string Descricao,
        string[] Temperamento, bool Vacinado, bool Castrado, string DataResgate);

    // Cria as tabelas (se o banco estiver vazio) e insere ONGs e pets na primeira execução.
    public static async Task ExecutarAsync(AppDbContext db, string? adminEmail = null, string? adminSenha = null)
    {
        await db.Database.EnsureCreatedAsync();

        // Cria a conta de administrador (se configurada e ainda não existir).
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminSenha))
        {
            var email = adminEmail.Trim().ToLowerInvariant();
            if (!await db.Usuarios.AnyAsync(u => u.Email == email))
            {
                db.Usuarios.Add(new Usuario
                {
                    Nome = "Administrador",
                    Email = email,
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword(adminSenha),
                    AceitouTermos = true,
                    AceitouLGPD = true
                });
                await db.SaveChangesAsync();
            }
        }
        if (await db.Pets.AnyAsync()) return;

        var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data", "pets.json"));
        var itens = JsonSerializer.Deserialize<List<PetSeed>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        // Troque pelos WhatsApps reais (55 + DDD + número).
        var ongs = new Dictionary<string, string>
        {
            ["ONG Patinhas do Bem"] = "5571991234001",
            ["Instituto Focinhos Felizes"] = "5571991234002",
            ["Abrigo Amigo Fiel"] = "5571991234003",
            ["Refúgio Patas Miúdas"] = "5571991234004"
        }.ToDictionary(o => o.Key, o => new Ong { Nome = o.Key, Whatsapp = o.Value });

        db.Pets.AddRange(itens.Select(p => new Pet
        {
            Nome = p.Nome, Especie = p.Especie, Raca = p.Raca, Porte = p.Porte, FaixaEtaria = p.FaixaEtaria,
            IdadeAnos = p.IdadeAnos, Sexo = p.Sexo, Cidade = p.Cidade, Estado = p.Estado, Ong = ongs[p.Ong],
            Foto = p.Foto, Descricao = p.Descricao, Temperamento = string.Join(',', p.Temperamento),
            Vacinado = p.Vacinado, Castrado = p.Castrado, DataResgate = p.DataResgate
        }));
        await db.SaveChangesAsync();
    }
}
