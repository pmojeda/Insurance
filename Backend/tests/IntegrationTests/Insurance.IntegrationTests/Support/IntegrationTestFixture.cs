using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Testcontainers.MongoDb;
using Testcontainers.PostgreSql;

namespace Insurance.IntegrationTests.Support;

// Arranque compartido: Postgres + Mongo con Testcontainers y WebApplicationFactory apuntando a esas cadenas.
// IsAvailable = false si Docker no está corriendo (los tests usan Skip.IfNot).
public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _postgres;
    private MongoDbContainer? _mongo;

    public WebApplicationFactory<Program>? Factory { get; private set; }

    // Indica si los contenedores y el host se pudieron crear (Docker disponible).
    public bool IsAvailable { get; private set; }

    public async Task InitializeAsync()
    {
        try
        {
            _postgres = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .Build();

            _mongo = new MongoDbBuilder()
                .WithImage("mongo:7")
                .Build();

            await _postgres.StartAsync();
            await _mongo.StartAsync();

            Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(Environments.Development);
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:PostgreSql"] = _postgres.GetConnectionString(),
                        ["Mongo:ConnectionString"] = _mongo.GetConnectionString(),
                        ["Mongo:DatabaseName"] = "insurance_it",
                        ["Jwt:Issuer"] = "it",
                        ["Jwt:Audience"] = "it",
                        ["Jwt:SigningKey"] = "integration-test-signing-key-32bytes-min!!",
                        ["Jwt:ExpiryMinutes"] = "60"
                    });
                });
            });

            IsAvailable = true;
        }
        catch (DockerUnavailableException)
        {
            IsAvailable = false;
            Factory = null;
            _postgres = null;
            _mongo = null;
        }
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null)
            await Factory.DisposeAsync();

        if (_mongo is not null)
            await _mongo.DisposeAsync();

        if (_postgres is not null)
            await _postgres.DisposeAsync();
    }
}
