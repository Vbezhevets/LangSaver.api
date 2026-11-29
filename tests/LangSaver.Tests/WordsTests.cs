    using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LangSaver.Tests;

public class WordsTests : IClassFixture<ApiFixture>
{

    private readonly HttpClient _client;

    public WordsTests(ApiFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }


    [Fact]
    public async Task CreateGetAndDeleteWord_ReturnsExpectedResults()
    {

        await AuthHelper.AuthorizeAsync(_client);

        var request =  new {
            Term = "Дом",
            FromLanguage = "ru",
            ToLanguage = "de",
            Translation = "Haus",
            Category = $"QA-{Guid.NewGuid()}"
        };

        using var response = await _client.PostAsJsonAsync("/words/", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var word = await response.Content.ReadFromJsonAsync<CreatedWord>();
        Assert.NotNull(word);
        Assert.NotEqual(Guid.Empty, word.Id);

        using var getResponse = await _client.GetAsync($"/words/{word.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var receivedWord = await getResponse.Content.ReadFromJsonAsync<CreatedWord>();
        Assert.NotNull(receivedWord);


        Assert.Equal(word.Id, receivedWord.Id);
        Assert.Equal(request.Term, receivedWord.Term);
        Assert.Equal(request.FromLanguage, receivedWord.Language);
        Assert.Equal(request.Category, receivedWord.Category);


        using var delResponse = await _client.DeleteAsync($"/words/{word.Id}");
        Assert.Equal(HttpStatusCode.NoContent,  delResponse.StatusCode);


        var deleteBody = await delResponse.Content.ReadAsStringAsync(); // var — string
        Console.WriteLine(deleteBody);
        Assert.Equal(HttpStatusCode.NoContent, delResponse.StatusCode);

        using var checkDeleteResponse = await _client.GetAsync($"/words/{word.Id}");
        Assert.Equal(HttpStatusCode.NotFound,  checkDeleteResponse.StatusCode);



    }

     private record CreatedWord(Guid Id, string Term, string Language, string? Category);

}
