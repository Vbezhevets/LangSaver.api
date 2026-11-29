using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LangSaver.Tests;

public class AuthorizationTests
    : IClassFixture<ApiFixture>
{
    private readonly HttpClient _client;

    public AuthorizationTests(ApiFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task GetWordsWithoutToken_Returns401()
    {
        using var response = await _client.GetAsync("/words/collection"); // var — HttpResponseMessage

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
