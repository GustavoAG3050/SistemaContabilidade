using System.Net.Http.Json;
using FluentAssertions;
using tcc.Auth;

namespace tcc.Tests.Integration.Infrastructure;

public static class AuthTestHelper
{
    public static async Task<string> RegisterAndGetTokenAsync(HttpClient client, string? suffix = null)
    {
        suffix ??= Guid.NewGuid().ToString("N");
        var letterSuffix = new string(suffix.Where(char.IsLetter).Take(8).ToArray());
        if (letterSuffix.Length < 3)
            letterSuffix = "Test";

        var email = $"user{suffix}@gmail.com";
        if (email.Length > 100)
            email = $"user{suffix[..20]}@gmail.com";

        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(
            "Usuario Teste",
            $"User{letterSuffix}",
            email,
            "Abc123"));

        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        auth.Should().NotBeNull();
        return auth!.Token;
    }

    public static void SetBearer(HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
}
