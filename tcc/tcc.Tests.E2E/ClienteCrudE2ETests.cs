using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using tcc.Auditoria;
using tcc.Data;
using tcc.Endpoints;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.E2E;

public class ClienteCrudE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ClienteCrudE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Jornada_Cliente_Criar_Atualizar_Excluir_GeraTresAuditorias()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client, "crud");
        AuthTestHelper.SetBearer(_client, token);

        var create = await _client.PostAsJsonAsync("/api/clientes", new ClienteRequest(
            "CRUD Cliente", "39053344705", "Rua CRUD", "11955554444"));
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var json = await create.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var id = Guid.Parse(json!.GetProperty("id").GetString()!);

        var update = await _client.PutAsJsonAsync($"/api/clientes/{id}", new ClienteRequest(
            "CRUD Atualizado", "39053344705", "Rua Nova", "11944443333"));
        update.StatusCode.Should().Be(HttpStatusCode.OK);

        var delete = await _client.DeleteAsync($"/api/clientes/{id}");
        delete.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logs = await db.AuditoriaLogs
            .Where(l => l.Modulo == AuditoriaModulo.Clientes)
            .ToListAsync();

        logs.Select(l => l.Acao).Should().Contain(AuditoriaAcao.Criar);
        logs.Select(l => l.Acao).Should().Contain(AuditoriaAcao.Atualizar);
        logs.Select(l => l.Acao).Should().Contain(AuditoriaAcao.Excluir);
        logs.Should().Contain(l => l.EntidadeId == id && l.Acao == AuditoriaAcao.Atualizar);
    }
}
