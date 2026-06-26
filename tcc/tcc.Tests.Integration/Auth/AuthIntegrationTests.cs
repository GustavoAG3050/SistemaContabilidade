using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using tcc.Auth;
using tcc.Tests.Integration.Infrastructure;

namespace tcc.Tests.Integration.Auth;

public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ComCredenciaisInvalidas_RetornaBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("naoexiste@gmail.com", "000000"));
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Clientes_SemToken_RetornaUnauthorized()
    {
        var response = await _client.GetAsync("/api/clientes");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_Login_AcessoProtegido_Funciona()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client);
        AuthTestHelper.SetBearer(_client, token);

        var response = await _client.GetAsync("/api/clientes");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Refresh_ComTokenValido_RetornaNovoToken()
    {
        var token = await AuthTestHelper.RegisterAndGetTokenAsync(_client);
        AuthTestHelper.SetBearer(_client, token);

        var response = await _client.PostAsync("/api/auth/refresh", null);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        payload.Should().NotBeNull();
        payload!.Token.Should().NotBeNullOrWhiteSpace();
    }
}
