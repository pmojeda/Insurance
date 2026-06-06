using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Insurance.IntegrationTests.Support;
using Xunit;

namespace Insurance.IntegrationTests;

// Pruebas de integración HTTP contra la API real (host + Postgres + Mongo en Testcontainers).
[Collection("integration")]
public sealed class InsuranceApiTests(IntegrationTestFixture fixture)
{
    // POST /api/quotes es público y devuelve prima > 0 usando reglas sembradas en Mongo.
    [SkippableFact]
    public async Task Create_quote_is_public_and_uses_mongo_rules()
    {
        Skip.IfNot(fixture.IsAvailable, "Docker is not available; start Docker to run integration tests.");
        using var httpClient = fixture.Factory!.CreateClient();

        var httpResponse = await httpClient.PostAsJsonAsync("/api/quotes", new
        {
            insuredValue = 100_000m,
            province = "Buenos Aires",
            propertyType = "House",
            coverageLevel = "Basic"
        });

        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await httpResponse.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("premium").GetDecimal().Should().BeGreaterThan(0);
        json.GetProperty("rulesVersion").GetInt32().Should().BeGreaterThan(0);
    }

    // GET /api/policies sin Bearer debe responder 401 Unauthorized.
    [SkippableFact]
    public async Task Policies_require_authentication()
    {
        Skip.IfNot(fixture.IsAvailable, "Docker is not available; start Docker to run integration tests.");
        using var httpClient = fixture.Factory!.CreateClient();

        var httpResponse = await httpClient.GetAsync("/api/policies");
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // Flujo completo: login con usuario demo → JWT → listado de pólizas no vacío.
    [SkippableFact]
    public async Task Login_and_get_policies_works_for_demo_user()
    {
        Skip.IfNot(fixture.IsAvailable, "Docker is not available; start Docker to run integration tests.");
        using var httpClient = fixture.Factory!.CreateClient();

        var loginResponse = await httpClient.PostAsJsonAsync("/api/auth/login", new
        {
            email = "demo@example.com",
            password = "Password1"
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginJson = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var token = loginJson.GetProperty("accessToken").GetString();
        token.Should().NotBeNullOrWhiteSpace();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/policies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var policiesResponse = await httpClient.SendAsync(request);

        policiesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await policiesResponse.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("policies").GetArrayLength().Should().BeGreaterThan(0);
    }
}
