namespace tcc.Data;

/// <summary>
/// Monta a connection string do MySQL a partir de DATABASE_URL, variáveis de ambiente ou Config/db.json.
/// </summary>
public sealed class MySqlSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 3306;
    public string Database { get; set; } = "sistema_estagio";
    public string User { get; set; } = "root";
    public string Password { get; set; } = "";
}

public static class MySqlConnectionBuilder
{
    public static MySqlSettings GetSettings(IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"];
        if (!string.IsNullOrWhiteSpace(databaseUrl))
            return ParseDatabaseUrl(databaseUrl);

        var settings = new MySqlSettings();
        configuration.GetSection("MySql").Bind(settings);
        return settings;
    }

    public static string BuildConnectionString(IConfiguration configuration)
    {
        var settings = GetSettings(configuration);
        return $"Server={settings.Host};Port={settings.Port};Database={settings.Database};User={settings.User};Password={settings.Password};CharSet=utf8mb4;";
    }

    private static MySqlSettings ParseDatabaseUrl(string databaseUrl)
    {
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);

        return new MySqlSettings
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 3306,
            Database = uri.AbsolutePath.TrimStart('/'),
            User = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : ""
        };
    }
}
