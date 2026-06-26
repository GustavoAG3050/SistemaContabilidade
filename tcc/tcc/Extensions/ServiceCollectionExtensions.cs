using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using tcc.Auditoria;
using tcc.Auth;
using tcc.Data;

namespace tcc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var connectionString = MySqlConnectionBuilder.BuildConnectionString(configuration);
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseMySql(connectionString, serverVersion);
            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging()
                       .LogTo(Console.WriteLine);
            }
        });

        services.AddMemoryCache();
        services.AddHttpClient("AwesomeEconomia", client =>
        {
            client.BaseAddress = new Uri("https://economia.awesomeapi.com.br/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        var jwtKey = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            if (environment.IsProduction())
                throw new InvalidOperationException("Jwt:Key não configurada. Defina a variável Jwt__Key no ambiente.");
            jwtKey = "SistemaEstagio_Dev_Secret_Key_Min32Chars!!";
        }

        var issuer = configuration["Jwt:Issuer"] ?? "SistemaEstagio";
        var audience = configuration["Jwt:Audience"] ?? "SistemaEstagio";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    NameClaimType = "name",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();

        return services;
    }
}
