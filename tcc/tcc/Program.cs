using Microsoft.EntityFrameworkCore;
using tcc.Data;
using tcc.Endpoints;
using tcc.Extensions;

namespace tcc;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddJsonFile("Config/db.json", optional: true, reloadOnChange: true);

        var port = Environment.GetEnvironmentVariable("PORT");
        if (!string.IsNullOrWhiteSpace(port))
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

        builder.AddServiceDefaults();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Description = "JWT: Bearer {token}",
                Name = "Authorization",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer"
            });
            c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        builder.Services.AddApplicationServices(builder.Configuration, builder.Environment);

        var frontendUrl = builder.Configuration["FRONTEND_URL"];
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("frontend", policy =>
            {
                policy.WithOrigins(frontendUrl ?? "http://localhost:5500")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseCors("frontend");
        if (!app.Environment.IsEnvironment("Testing") && string.IsNullOrWhiteSpace(port))
            app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        if (!app.Environment.IsEnvironment("Testing"))
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            await DatabaseInitializer.InitializeAsync(db, logger, app.Configuration);
        }

        app.MapAuthEndpoints();
        app.MapApiEndpoints();

        await app.RunAsync();
    }
}

public partial class Program { }
