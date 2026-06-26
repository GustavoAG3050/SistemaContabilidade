using FluentAssertions;
using Microsoft.Extensions.Configuration;
using tcc.Auth;
using tcc.cadastro;

namespace tcc.Tests.Unit.Auth;

public class JwtTokenServiceTests
{
    [Fact]
    public void GerarToken_RetornaTokenNaoVazio()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "Test_Key_Minimum_32_Characters_Long!!",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpirationMinutes"] = "60"
            })
            .Build();

        var service = new JwtTokenService(config);
        var usuario = new Usuario("Test", "test@gmail.com", "TestUser", BCrypt.Net.BCrypt.HashPassword("123456"));
        var token = service.GerarToken(usuario);
        token.Should().NotBeNullOrWhiteSpace();
    }
}
