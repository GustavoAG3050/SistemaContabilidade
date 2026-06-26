using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using tcc.Data;
using tcc.Endpoints;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.E2E;

public class FornecedorRelatorioE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public FornecedorRelatorioE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Jornada_Fornecedor_Compra_Consulta_Relatorio()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client, "forn");
        AuthTestHelper.SetBearer(_client, token);

        var fornResponse = await _client.PostAsJsonAsync("/api/fornecedores", new FornecedorRequest(
            "Bebida", "11222333000181", "Rua Forn", "11966665555", "forn@gmail.com"));
        fornResponse.EnsureSuccessStatusCode();
        var fornJson = await fornResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var fornId = Guid.Parse(fornJson!.GetProperty("id").GetString()!);

        var catResponse = await _client.PostAsJsonAsync("/api/categorias", new CategoriaRequest("Cat Forn E2E"));
        catResponse.EnsureSuccessStatusCode();
        var catJson = await catResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var categoryId = Guid.Parse(catJson!.GetProperty("id").GetString()!);

        var itemResponse = await _client.PostAsJsonAsync("/api/itens", new ItemRequest(
            "Item Forn", "Descricao item", categoryId, 5m, 50));
        itemResponse.EnsureSuccessStatusCode();
        var itemJson = await itemResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var itemId = Guid.Parse(itemJson!.GetProperty("id").GetString()!);

        var compraResponse = await _client.PostAsJsonAsync("/api/compras-fornecedor", new CompraFornecedorRequest(
            fornId, itemId, 10, DateTime.UtcNow));
        compraResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var fornecedores = await _client.GetAsync("/api/fornecedores");
        fornecedores.EnsureSuccessStatusCode();

        var relatorioAudit = await _client.PostAsJsonAsync("/api/auditoria/relatorio",
            new { tipo = "fornecedores", filtros = new { tipo = "bebidas" } });
        relatorioAudit.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await db.AuditoriaLogs.CountAsync()).Should().BeGreaterThanOrEqualTo(5);
    }
}
