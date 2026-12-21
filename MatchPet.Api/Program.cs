using MatchPet.Api.Data;
using MatchPet.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// ---------- Conexão com o banco, montada por partes ----------
// 1) O texto padrão (servidor, porta, banco, usuário) vem do appsettings.json.
var partes = new MySqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Falta a configuração ConnectionStrings:DefaultConnection."));

// 2) A senha vem de fora (User Secrets ou variável de ambiente Db__Password).
var senha = builder.Configuration["Db:Password"];
if (!string.IsNullOrEmpty(senha))
{
    partes.Password = senha;
}

builder.Services.AddSingleton(new ConexaoBanco(partes.ConnectionString));

// ---------- Serviços da API ----------
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(partes.ConnectionString,
    new MySqlServerVersion(new Version(8, 0, 36)), m => m.EnableRetryOnFailure()));

var segredo = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(segredo) || segredo.Length < 32)
    throw new InvalidOperationException("Configure Jwt:Key (variável Jwt__Key) com pelo menos 32 caracteres.");
var chave = TokenService.CriarChave(segredo);
builder.Services.AddSingleton(new TokenService(chave, builder.Configuration["Admin:Email"])); 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = chave,
        ValidateIssuer = false,
        ValidateAudience = false,
        RoleClaimType = "role"
    };
});

// Endereços do front autorizados (variável Cors__Origins, separados por vírgula).
var origens = (builder.Configuration["Cors:Origins"] ?? "http://localhost:4200")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(o => o.TrimEnd('/')).ToArray();
builder.Services.AddCors(o => o.AddDefaultPolicy(c => c.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
    });
});

var app = builder.Build();

// Swagger ligado em qualquer ambiente (a Sprint 4 pede testar online).
app.UseSwagger();
app.UseSwaggerUI();

// O HTTPS na nuvem é feito pelo provedor, antes de chegar na API.
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var escopo = app.Services.CreateScope())
{
    await Seed.ExecutarAsync(escopo.ServiceProvider.GetRequiredService<AppDbContext>(),
    app.Configuration["Admin:Email"], app.Configuration["Admin:Senha"]);
}

app.Run();