using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Task1Framework.Models;

namespace Task1Framework.Tests;

[Trait("Practice", "1")]
[Trait("Suite", "Мини веб-служба — интеграционные тесты API")]
public class ItemsApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact(DisplayName = "[Практика 1] GET /api/items: ответ 200 и в списке есть начальная запись (seed)")]
    public async Task Get_list_returns_ok_and_seed()
    {
        var res = await _client.GetAsync("/api/items");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var list = await res.Content.ReadFromJsonAsync<List<StudyItem>>();
        Assert.NotNull(list);
        Assert.NotEmpty(list);
    }

    [Fact(DisplayName = "[Практика 1] POST создаёт элемент и GET по id возвращает те же данные (круговой сценарий)")]
    public async Task Post_then_get_roundtrip()
    {
        var create = new CreateItemRequest { Title = "Интеграционный тест", EstimatedHours = 1m };
        var post = await _client.PostAsJsonAsync("/api/items", create);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<StudyItem>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/items/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var again = await get.Content.ReadFromJsonAsync<StudyItem>();
        Assert.Equal(created.Id, again!.Id);
        Assert.Equal("Интеграционный тест", again.Title);
    }

    [Fact(DisplayName = "[Практика 1] GET несуществующего id: 404 и единый JSON-формат ошибки с requestId и заголовком X-Request-Id")]
    public async Task Get_unknown_id_returns_not_found_envelope_with_request_id()
    {
        var id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
        var res = await _client.GetAsync($"/api/items/{id}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
        Assert.True(res.Headers.TryGetValues("X-Request-Id", out _));

        await using var stream = await res.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var err = doc.RootElement.GetProperty("error");
        Assert.Equal("NOT_FOUND", err.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(err.GetProperty("requestId").GetString()));
    }

    [Fact(DisplayName = "[Практика 1] POST с невалидными полями: 400, код VALIDATION_ERROR и requestId в теле")]
    public async Task Post_invalid_returns_validation_error()
    {
        var create = new CreateItemRequest { Title = "", EstimatedHours = -1m };
        var post = await _client.PostAsJsonAsync("/api/items", create);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadFromJsonAsync<ApiErrorEnvelope>();
        Assert.NotNull(body?.Error);
        Assert.Equal("VALIDATION_ERROR", body.Error.Code);
        Assert.False(string.IsNullOrWhiteSpace(body.Error.RequestId));
    }

    [Fact(DisplayName = "[Практика 1] GET списка с query sortBy/order/minHours: сортировка по часам по убыванию")]
    public async Task Get_list_supports_sort_and_filter()
    {
        await _client.PostAsJsonAsync("/api/items", new CreateItemRequest { Title = "B", EstimatedHours = 5m });
        await _client.PostAsJsonAsync("/api/items", new CreateItemRequest { Title = "A", EstimatedHours = 10m });

        var res = await _client.GetAsync("/api/items?sortBy=hours&order=desc&minHours=5");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var list = await res.Content.ReadFromJsonAsync<List<StudyItem>>();
        Assert.NotNull(list);
        Assert.True(list.Count >= 2);
        for (var i = 1; i < list.Count; i++)
            Assert.True(list[i - 1].EstimatedHours >= list[i].EstimatedHours);
    }
}
