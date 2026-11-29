using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace LangSaver.Tests;

public sealed class ApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .Build();

    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _database.StartAsync();
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = _database.GetConnectionString(),
                    ["JwtSettings:Issuer"] = "LangSaver.Tests",
                    ["JwtSettings:Audience"] = "LangSaver.Tests",
                    ["JwtSettings:Key"] = "test-only-key-never-use-in-production-12345",
                    ["JwtSettings:ExpirationMinutes"] = "30",
                    ["LibreTranslate:BaseUrl"] = "http://localhost:5000/"
                }))
            .ConfigureTestServices(services => services.PostConfigure<JwtBearerOptions>("Bearer", options =>
            {
                options.TokenValidationParameters.ValidIssuer = "LangSaver.Tests";
                options.TokenValidationParameters.ValidAudience = "LangSaver.Tests";
                options.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("test-only-key-never-use-in-production-12345"));
            })));

        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<LangSaverDbContext>().Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        try
        {
            if (Factory is not null)
                await Factory.DisposeAsync();
        }
        finally
        {
            await _database.DisposeAsync();
        }
    }
}
