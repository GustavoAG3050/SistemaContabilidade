using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using tcc.Data;
using tcc.Services;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.Integration.Compras;

public class CompraFornecedorIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public CompraFornecedorIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Finalizar_Compra_GravaCompraERepoeEstoque()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client);
        AuthTestHelper.SetBearer(_client, token);

        var cnpj = $"{DateTime.UtcNow.Ticks}".PadLeft(14, '0')[..14];
        var fornecedorRes = await _client.PostAsJsonAsync("/api/fornecedores", new
        {
            tipoCompra = "Comida",
            cnpj,
            endereco = "Rua Teste 1",
            telefone = "11999999999",
            email = $"forn{cnpj}@test.com"
        });
        fornecedorRes.EnsureSuccessStatusCode();
        var fornecedorJson = await fornecedorRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var fornecedorId = Guid.Parse(fornecedorJson.GetProperty("id").GetString()!);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await CatalogoFornecedorService.EnsureCatalogoItensAsync(db);

        var item = await db.Itens.FirstAsync(i => i.Nome == "Bolacha");
        var estoqueAntes = item.QuantidadeEstoque;

        var finalizarRes = await _client.PostAsJsonAsync("/api/compras-fornecedor/finalizar", new
        {
            fornecedorId,
            itens = new[] { new { nomeProduto = "Bolacha", quantidade = 2 } }
        });
        finalizarRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var compras = await db.ComprasFornecedor
            .Where(c => c.FornecedorId == fornecedorId && c.IsAtivo)
            .ToListAsync();
        compras.Should().HaveCount(1);
        compras[0].Quantidade.Should().Be(2);

        await db.Entry(item).ReloadAsync();
        item.QuantidadeEstoque.Should().Be(estoqueAntes + 2);
    }
}
