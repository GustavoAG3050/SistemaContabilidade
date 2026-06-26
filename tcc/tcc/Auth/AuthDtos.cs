using System.Text.Json.Serialization;

namespace tcc.Auth;

public record RegisterRequest(
    [property: JsonPropertyName("nome")] string Nome, 
    [property: JsonPropertyName("username")] string Username, 
    [property: JsonPropertyName("email")] string Email, 
    [property: JsonPropertyName("password")] string Password);

public record LoginRequest(string Identifier, string Password);
public record AuthResponse(string Token, string Nome, string Email);
