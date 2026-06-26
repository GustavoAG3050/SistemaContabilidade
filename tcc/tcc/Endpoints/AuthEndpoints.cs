using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using tcc.Auditoria;
using tcc.Auth;
using tcc.cadastro;
using tcc.Data;

namespace tcc.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth");

        auth.MapPost("/register", async (
            RegisterRequest request,
            AppDbContext db,
            IJwtTokenService jwt,
            IAuditoriaService auditoria) =>
        {
            try
            {
                Usuario.ValidarSenhaParaCadastro(request.Password);
                var email = request.Email.Trim().ToLowerInvariant();
                var username = request.Username.Trim();

                if (await db.Usuarios.AnyAsync(u => u.Email == email))
                    return Results.BadRequest(new { erro = "Este email já está cadastrado." });

                if (await db.Usuarios.AnyAsync(u => u.Username == username))
                    return Results.BadRequest(new { erro = "Este nome de usuário já está em uso." });

                var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                var usuario = new Usuario(request.Nome.Trim(), email, username, hash);
                
                // Adiciona e salva o usuário
                await db.Usuarios.AddAsync(usuario);
                await db.SaveChangesAsync();

                // Registra auditoria após salvar com sucesso
                try
                {
                    await auditoria.RegistrarSistemaAsync(
                        usuario.Nome, usuario.Username, usuario.Email, AuditoriaAcao.Register, AuditoriaModulo.Auth,
                        usuario.Id, new { usuario.Username });
                }
                catch (Exception ex)
                {
                    // Log do erro de auditoria, mas não falha o registro
                    Console.WriteLine($"Erro ao registrar auditoria: {ex.Message}");
                }

                var token = jwt.GerarToken(usuario);
                return Results.Ok(new AuthResponse(token, usuario.Nome, usuario.Email));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        auth.MapPost("/login", async (
            LoginRequest request,
            AppDbContext db,
            IJwtTokenService jwt,
            IAuditoriaService auditoria) =>
        {
            try
            {
                Usuario.ValidarSenhaParaLogin(request.Password);
                var identifier = request.Identifier.Trim();
                var email = identifier.ToLowerInvariant();

                var usuario = await db.Usuarios
                    .FirstOrDefaultAsync(u => u.IsAtivo && (u.Email == email || u.Username == identifier));

                if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
                    return Results.BadRequest(new { erro = "Credenciais não encontradas. Verifique cadastro e senha." });

                await auditoria.RegistrarSistemaAsync(
                    usuario.Nome, usuario.Username, usuario.Email, AuditoriaAcao.Login, AuditoriaModulo.Auth, usuario.Id);

                var token = jwt.GerarToken(usuario);
                return Results.Ok(new AuthResponse(token, usuario.Nome, usuario.Email));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        auth.MapPost("/refresh", async (
            HttpContext http,
            AppDbContext db,
            IJwtTokenService jwt) =>
        {
            var userIdClaim = http.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? http.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Results.Unauthorized();

            var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.IsAtivo && u.Id == userId);
            if (usuario is null)
                return Results.Unauthorized();

            var token = jwt.GerarToken(usuario);
            return Results.Ok(new AuthResponse(token, usuario.Nome, usuario.Email));
        }).RequireAuthorization();
    }
}
