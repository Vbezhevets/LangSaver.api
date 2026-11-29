using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace LangSaver.Tests;
public class AuthHelper {
    private record AuthResponse (  Guid UserId, string AccessToken);

    public static async Task AuthorizeAsync(HttpClient client)
    {

         var token = await GetTokenAsync(client);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
    public static async Task<string> GetTokenAsync(HttpClient client)
    {


        var request = new
        {
            email = $"test-{Guid.NewGuid():N}@example.test",
            password = $"Test-{Guid.NewGuid():N}1"
        };

        using var response = await client.PostAsJsonAsync("/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>(); // var — AuthResponse?

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));

        return result.AccessToken;
    }
}
