namespace MatchPet.Api.Models;

public class Usuario
{
    public long Id { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string SenhaHash { get; set; } = "";
    public bool AceitouTermos { get; set; }
    public bool AceitouLGPD { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

public class Ong
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Whatsapp { get; set; } = "";
}

public class Pet
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Especie { get; set; } = "";
    public string Raca { get; set; } = "";
    public string Porte { get; set; } = "";
    public string FaixaEtaria { get; set; } = "";
    public int IdadeAnos { get; set; }
    public string Sexo { get; set; } = "";
    public string Cidade { get; set; } = "";
    public string Estado { get; set; } = "";
    public int OngId { get; set; }
    public Ong Ong { get; set; } = null!;
    public string Foto { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Temperamento { get; set; } = ""; // separado por vírgula
    public bool Vacinado { get; set; }
    public bool Castrado { get; set; }
    public string DataResgate { get; set; } = "";  // yyyy-MM-dd
}

public class Match
{
    public int Id { get; set; }
    public long UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public string Status { get; set; } = "aguardando_contato";
    public DateTime DataMatch { get; set; } = DateTime.UtcNow;
}
