using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using tcc.Data;
using tcc.Services;

namespace tcc.Tests.Integration.Data;

public class DatabaseInitializerIntegrationTests
{
    [Fact]
    public async Task InitializeAsync_AposEnsureCreated_PopulaCatalogoFornecedor()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MySql:Host"] = "localhost",
                ["MySql:Port"] = "3306",
                ["MySql:Database"] = "teste",
                ["MySql:User"] = "root",
                ["MySql:Password"] = ""
            })
            .Build();

        await DatabaseInitializer.InitializeAsync(db, NullLogger.Instance, configuration);

        (await db.Categorias.AnyAsync(c => c.Nome == "Comida")).Should().BeTrue();
        (await db.Categorias.AnyAsync(c => c.Nome == "Bebida")).Should().BeTrue();
        (await db.Itens.AnyAsync()).Should().BeTrue();
    }
}
