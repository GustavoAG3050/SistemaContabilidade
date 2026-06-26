using System.Security.Claims;

namespace tcc.Auditoria;

public sealed class AuditoriaEndpointFilter(IAuditoriaService auditoria) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var result = await next(context);

        if (!IsSuccess(result))
            return result;

        var http = context.HttpContext;
        var (acao, modulo) = ResolverAcaoModulo(http.Request.Method, http.Request.Path.Value ?? string.Empty);
        if (acao is null || modulo is null)
            return result;

        Guid? entidadeId = null;
        if (http.Request.RouteValues.TryGetValue("id", out var idValue) && Guid.TryParse(idValue?.ToString(), out var parsed))
            entidadeId = parsed;

        var detalhes = http.Request.QueryString.HasValue
            ? new { path = http.Request.Path.Value, query = http.Request.QueryString.Value }
            : (object?)new { path = http.Request.Path.Value };

        await auditoria.RegistrarAsync(http.User, acao, modulo, entidadeId, detalhes);

        return result;
    }

    private static bool IsSuccess(object? result)
    {
        if (result is IStatusCodeHttpResult statusResult)
        {
            var code = statusResult.StatusCode ?? StatusCodes.Status200OK;
            return code is >= 200 and < 300;
        }

        var typeName = result?.GetType().Name ?? string.Empty;
        return !typeName.Contains("Problem", StringComparison.OrdinalIgnoreCase);
    }

    internal static (string? Acao, string? Modulo) ResolverAcaoModulo(string method, string path)
    {
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length < 2 || segments[0] != "api")
            return (null, null);

        var resource = segments[1].ToLowerInvariant();
        var modulo = resource switch
        {
            "clientes" => AuditoriaModulo.Clientes,
            "funcionarios" => AuditoriaModulo.Funcionarios,
            "fornecedores" => AuditoriaModulo.Fornecedores,
            "categorias" => AuditoriaModulo.Categorias,
            "itens" => AuditoriaModulo.Itens,
            "vendas" => AuditoriaModulo.Vendas,
            "compras-fornecedor" => AuditoriaModulo.ComprasFornecedor,
            "cambio" => AuditoriaModulo.Cambio,
            _ => null
        };

        if (modulo is null)
            return (null, null);

        var acao = method.ToUpperInvariant() switch
        {
            "GET" => AuditoriaAcao.Consultar,
            "POST" => AuditoriaAcao.Criar,
            "PUT" => AuditoriaAcao.Atualizar,
            "DELETE" => AuditoriaAcao.Excluir,
            _ => null
        };

        return (acao, modulo);
    }
}
