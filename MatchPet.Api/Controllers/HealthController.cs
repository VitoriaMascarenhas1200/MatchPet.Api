using MatchPet.Api.Data;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace MatchPet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // [controller] vira "health" -> /api/health
public class HealthController : ControllerBase
{
    private readonly ConexaoBanco _conexaoBanco;
    private readonly ILogger<HealthController> _logger;

    public HealthController(ConexaoBanco conexaoBanco, ILogger<HealthController> logger)
    {
        _conexaoBanco = conexaoBanco;
        _logger = logger;
    }

    // GET /api/health  -> a API está de pé?
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok" });

    // GET /api/health/banco  -> a API consegue falar com o MySQL?
    [HttpGet("banco")]
    public async Task<IActionResult> GetBanco()
    {
        try
        {
            // Conexão "na mão": abrimos, rodamos um SELECT 1 e fechamos.
            await using var conexao = new MySqlConnection(_conexaoBanco.ConnectionString);
            await conexao.OpenAsync();

            await using var comando = new MySqlCommand("SELECT 1", conexao);
            await comando.ExecuteScalarAsync();

            return Ok(new { status = "ok", banco = "conectado" });
        }
        catch (MySqlException ex)
        {
            // O detalhe do erro vai só para o log do servidor (RS19).
            _logger.LogError(ex, "Falha ao conectar no MySQL.");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { status = "erro", banco = "indisponivel" });
        }
    }
}