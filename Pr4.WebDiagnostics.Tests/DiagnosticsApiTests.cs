using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Pr4.WebDiagnostics.Tests;

[Trait("Practice", "4")]
[Trait("Suite", "Диагностика — health и OpenAPI")]
public sealed class DiagnosticsApiTests
{
    [Fact(DisplayName = "[Практика 4] GET /health: 200 и тело в статусе Healthy")]
    public async Task Health_returns_ok_and_healthy_text()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var res = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadAsStringAsync();
        Assert.Contains("Healthy", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "[Практика 4] GET /swagger/v1/swagger.json: 200 и JSON с openapi версии")]
    public async Task Swagger_spec_is_available()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var res = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var media = res.Content.Headers.ContentType?.MediaType;
        Assert.Equal("application/json", media);
        var json = await res.Content.ReadAsStringAsync();
        Assert.Contains("\"openapi\"", json);
    }

    [Fact(DisplayName = "[Практика 4] GET /api/info: 200 и JSON с полем service")]
    public async Task Info_endpoint_returns_payload()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var res = await client.GetAsync("/api/info");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var json = await res.Content.ReadAsStringAsync();
        Assert.Contains("Pr4.WebDiagnostics", json);
    }
}
