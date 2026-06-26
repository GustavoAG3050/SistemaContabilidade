using System.Security.Claims;

namespace tcc.Auditoria;

public interface IAuditoriaService
{
    Task RegistrarAsync(
        ClaimsPrincipal? usuario,
        string acao,
        string modulo,
        Guid? entidadeId = null,
        object? detalhes = null,
        CancellationToken cancellationToken = default);

    Task RegistrarSistemaAsync(
        string usuarioNome,
        string usuarioUsername,
        string usuarioEmail,
        string acao,
        string modulo,
        Guid? entidadeId = null,
        object? detalhes = null,
        CancellationToken cancellationToken = default);
}
