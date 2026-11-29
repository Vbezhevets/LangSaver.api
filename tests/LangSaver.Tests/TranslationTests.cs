using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using Microsoft.IdentityModel.Tokens;

namespace LangSaver.Tests;

public class TranslationTests : IClassFixture<ApiFixture>
{

    private readonly HttpClient _client;

    public TranslationTests(ApiFixture fixture)
    {
       _client = fixture.Factory.CreateClient();
    }




    [Theory]
    [InlineData("de", " DE")]
    [InlineData("de", " De ")]
    [InlineData("de", "de")]
    [InlineData("  de ", "de")]
    // [InlineData("de", "en")]



    public async Task Translate_SameLanguages_Returns400(string fromLanguage, string toLanguage)
    {

        await AuthHelper.AuthorizeAsync(_client);


        var  request = new
        {
            text = "Hause",
            fromLanguage,
            toLanguage
        };

        using var response = await _client.PostAsJsonAsync("/words/translate", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);


        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.NotNull(error);
        Assert.Equal("Source and target languages must be different.", error.Message);

    }


    private record ErrorResponse(string Message);
    private record CreatedWord(Guid id, string term);


}
