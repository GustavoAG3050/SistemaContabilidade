using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using tcc.Data;
using tcc.Endpoints;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.E2E;

public class VendaCompletaE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public VendaCompletaE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Jornada_Register_Categoria_Item_Cliente_Venda()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client, "venda");
        AuthTestHelper.SetBearer(_client, token);

        var catResponse = await _client.PostAsJsonAsync("/api/categorias", new CategoriaRequest("Cat E2E"));
        catResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var catJson = await catResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var categoryId = Guid.Parse(catJson!.GetProperty("id").GetString()!);

        var itemResponse = await _client.PostAsJsonAsync("/api/itens", new ItemRequest(
            "Item E2E", "Descricao E2E", categoryId, 10m, 100));
        itemResponse.EnsureSuccessStatusCode();
        var itemJson = await itemResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var itemId = Guid.Parse(itemJson!.GetProperty("id").GetString()!);

        var cpfFunc = $"{Random.Shared.Next(100000000, 999999999):D9}{Random.Shared.Next(10, 99):D2}";
        var funcResponse = await _client.PostAsJsonAsync("/api/funcionarios", new FuncionarioRequest(
            "Func E2E", cpfFunc, "Vendedor", "11988887777"));
        funcResponse.EnsureSuccessStatusCode();
        var funcJson = await funcResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var funcId = Guid.Parse(funcJson!.GetProperty("id").GetString()!);

        var cpfCli = $"{Random.Shared.Next(100000000, 999999999):D9}{Random.Shared.Next(10, 99):D2}";
        var cliResponse = await _client.PostAsJsonAsync("/api/clientes", new ClienteRequest(
            "Cliente E2E", cpfCli, "Rua E2E", "11977776666"));
        cliResponse.EnsureSuccessStatusCode();
        var cliJson = await cliResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var cliId = Guid.Parse(cliJson!.GetProperty("id").GetString()!);

        var vendaResponse = await _client.PostAsJsonAsync("/api/vendas", new CreateVendaRequest(
            cliId, funcId, [new CreateVendaItem(itemId, 2)]));
        vendaResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var vendasList = await _client.GetAsync("/api/vendas");
        vendasList.EnsureSuccessStatusCode();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var auditCount = await db.AuditoriaLogs.CountAsync();
        auditCount.Should().BeGreaterThanOrEqualTo(5);
    }
}
