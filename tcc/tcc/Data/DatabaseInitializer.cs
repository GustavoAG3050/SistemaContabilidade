using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using tcc.Services;

namespace tcc.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        AppDbContext db,
        ILogger logger,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var settings = MySqlConnectionBuilder.GetSettings(configuration);
        logger.LogInformation(
            "Banco MySQL: {Host}:{Port}/{Database}",
            settings.Host,
            settings.Port,
            settings.Database);

        try
        {
            var isMySql = db.Database.ProviderName?.Contains("MySql", StringComparison.OrdinalIgnoreCase) == true;
            if (isMySql)
            {
                var pending = await db.Database.GetPendingMigrationsAsync(cancellationToken);
                if (pending.Any())
                {
                    logger.LogInformation("Aplicando migrations: {Migrations}", string.Join(", ", pending));
                    await db.Database.MigrateAsync(cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
        }
        finally
        {
            if (await db.Database.CanConnectAsync(cancellationToken))
            {
                await CatalogoFornecedorService.EnsureCatalogoItensAsync(db, cancellationToken);
                logger.LogInformation("Catálogo de compras (Comida/Bebida) verificado.");
            }
        }
    }
}
