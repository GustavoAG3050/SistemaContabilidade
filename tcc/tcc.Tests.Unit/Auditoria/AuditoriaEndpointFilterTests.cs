using FluentAssertions;
using tcc.Auditoria;

namespace tcc.Tests.Unit.Auditoria;

public class AuditoriaEndpointFilterTests
{
    [Theory]
    [InlineData("GET", "/api/clientes", AuditoriaAcao.Consultar, AuditoriaModulo.Clientes)]
    [InlineData("POST", "/api/fornecedores", AuditoriaAcao.Criar, AuditoriaModulo.Fornecedores)]
    [InlineData("PUT", "/api/itens/00000000-0000-0000-0000-000000000001", AuditoriaAcao.Atualizar, AuditoriaModulo.Itens)]
    [InlineData("DELETE", "/api/categorias/00000000-0000-0000-0000-000000000001", AuditoriaAcao.Excluir, AuditoriaModulo.Categorias)]
    public void ResolverAcaoModulo_MapeiaCorretamente(string method, string path, string acao, string modulo)
    {
        var (resolvedAcao, resolvedModulo) = AuditoriaEndpointFilter.ResolverAcaoModulo(method, path);
        resolvedAcao.Should().Be(acao);
        resolvedModulo.Should().Be(modulo);
    }
}
