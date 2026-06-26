using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using tcc.cadastro;

namespace tcc.Auth;

public interface IJwtTokenService
{
    string GerarToken(Usuario usuario);
}

public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public string GerarToken(Usuario usuario)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada.");
        var issuer = configuration["Jwt:Issuer"] ?? "SistemaEstagio";
        var audience = configuration["Jwt:Audience"] ?? "SistemaEstagio";
        var expirationMinutes = int.TryParse(configuration["Jwt:ExpirationMinutes"], out var min) ? min : 480;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim("name", usuario.Nome),
            new Claim("username", usuario.Username),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim("email", usuario.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
