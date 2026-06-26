using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using tcc.Data;
using tcc.Endpoints;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.Integration.Clientes;

public class ClienteIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ClienteIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostCliente_CriaRegistro_E_GeraAuditoria()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client, "cli");
        AuthTestHelper.SetBearer(_client, token);

        var response = await _client.PostAsJsonAsync("/api/clientes", new ClienteRequest(
            "Cliente Teste", "52998224725", "Rua Teste", "11999999999"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logs = await db.AuditoriaLogs.Where(l => l.Modulo == "Clientes" && l.Acao == "Criar").ToListAsync();
        logs.Should().NotBeEmpty();
        logs[0].UsuarioEmail.Should().Contain("@gmail.com");
    }
}
