using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using tcc.Auditoria;
using tcc.Data;

namespace tcc.Tests.Unit.Auditoria;

public class AuditoriaServiceTests
{
    [Fact]
    public async Task RegistrarAsync_PersisteLogNoBanco()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new AppDbContext(options);
        var service = new AuditoriaService(db);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, "Maria"),
            new Claim("username", "MariaUser"),
            new Claim(ClaimTypes.Email, "maria@gmail.com")
        }, "Test"));

        await service.RegistrarAsync(user, AuditoriaAcao.Criar, AuditoriaModulo.Clientes, Guid.NewGuid(), new { nome = "Cliente X" });

        var logs = await db.AuditoriaLogs.ToListAsync();
        logs.Should().HaveCount(1);
        logs[0].UsuarioNome.Should().Be("Maria");
        logs[0].UsuarioUsername.Should().Be("MariaUser");
        logs[0].UsuarioEmail.Should().Be("maria@gmail.com");
        logs[0].Acao.Should().Be(AuditoriaAcao.Criar);
        logs[0].Modulo.Should().Be(AuditoriaModulo.Clientes);
    }
}
