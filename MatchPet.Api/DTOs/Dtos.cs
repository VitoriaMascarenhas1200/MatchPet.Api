using System.ComponentModel.DataAnnotations;
using MatchPet.Api.Models;

namespace MatchPet.Api.DTOs;

public record CadastroDto(
    [Required, StringLength(100, MinimumLength = 2)] string Nome,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Required, StringLength(72, MinimumLength = 8)] string Senha,
    bool AceitouTermos,
    bool AceitouLGPD);

public record LoginDto([Required] string Email, [Required] string Senha);

public record UsuarioDto(long Id, string Nome, string Email, bool AceitouTermos, bool AceitouLGPD, DateTime CriadoEm, string Token, string Papel);

public record PetDto(int Id, string Nome, string Especie, string Raca, string Porte, string FaixaEtaria,
    int IdadeAnos, string Sexo, string Cidade, string Estado, string Ong, string Foto, string Descricao,
    string[] Temperamento, bool Vacinado, bool Castrado, string DataResgate)
{
    public static PetDto De(Pet p) => new(p.Id, p.Nome, p.Especie, p.Raca, p.Porte, p.FaixaEtaria, p.IdadeAnos,
        p.Sexo, p.Cidade, p.Estado, p.Ong.Nome, p.Foto, p.Descricao,
        p.Temperamento.Split(',', StringSplitOptions.RemoveEmptyEntries), p.Vacinado, p.Castrado, p.DataResgate);
}

public record MatchDto(PetDto Pet, string Status, DateTime DataMatch, string OngWhatsapp);

public record AtualizarUsuarioDto(
    [Required, StringLength(100, MinimumLength = 2)] string Nome,
    [Required, EmailAddress, StringLength(150)] string Email);

public record AlterarSenhaDto(
    [Required] string SenhaAtual,
    [Required, StringLength(72, MinimumLength = 8)] string NovaSenha);

public record ConfirmarSenhaDto([Required] string Senha);

public record AtualizarStatusDto([Required] string Status);

// Pet completo para o painel do administrador (entrada e saída).
public record PetAdminDto(
    int Id,
    [Required, StringLength(80, MinimumLength = 2)] string Nome,
    [Required, StringLength(40)] string Especie,
    [Required, StringLength(80)] string Raca,
    [Required, StringLength(20)] string Porte,
    [Required, StringLength(20)] string FaixaEtaria,
    [Range(0, 40)] int IdadeAnos,
    [Required, StringLength(10)] string Sexo,
    [Required, StringLength(80)] string Cidade,
    [Required, StringLength(2, MinimumLength = 2)] string Estado,
    [Range(1, int.MaxValue)] int OngId,
    [Required, StringLength(300)] string Foto,
    [Required, StringLength(1000)] string Descricao,
    [StringLength(200)] string? Temperamento,
    bool Vacinado,
    bool Castrado,
    [Required, RegularExpression(@"^\d{4}-\d{2}-\d{2}$")] string DataResgate);

public record OngDto(int Id, string Nome);

public record MatchAdminDto(int Id, string UsuarioNome, string UsuarioEmail, int PetId, string PetNome,
    string Ong, string Status, DateTime DataMatch);