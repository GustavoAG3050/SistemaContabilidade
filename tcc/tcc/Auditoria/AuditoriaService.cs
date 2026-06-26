using System.Security.Claims;
using System.Text.Json;
using tcc.Data;

namespace tcc.Auditoria;

public sealed class AuditoriaService(AppDbContext db) : IAuditoriaService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public async Task RegistrarAsync(
        ClaimsPrincipal? usuario,
        string acao,
        string modulo,
        Guid? entidadeId = null,
        object? detalhes = null,
        CancellationToken cancellationToken = default)
    {
        var nome = usuario?.FindFirstValue(ClaimTypes.Name) ?? usuario?.FindFirstValue("name") ?? "Desconhecido";
        var username = usuario?.FindFirstValue("username") ?? nome;
        var email = usuario?.FindFirstValue(ClaimTypes.Email) ?? usuario?.FindFirstValue("email") ?? "desconhecido@local";
        await RegistrarSistemaAsync(nome, username, email, acao, modulo, entidadeId, detalhes, cancellationToken);
    }

    public async Task RegistrarSistemaAsync(
        string usuarioNome,
        string usuarioUsername,
        string usuarioEmail,
        string acao,
        string modulo,
        Guid? entidadeId = null,
        object? detalhes = null,
        CancellationToken cancellationToken = default)
    {
        string? detalhesJson = detalhes switch
        {
            null => null,
            string s => s,
            _ => JsonSerializer.Serialize(detalhes, JsonOptions)
        };

        var log = new AuditoriaLog(usuarioNome, usuarioUsername, usuarioEmail, acao, modulo, entidadeId, detalhesJson);
        await db.AuditoriaLogs.AddAsync(log, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
