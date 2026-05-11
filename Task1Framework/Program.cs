using System.Net;
using Task1Framework.Infrastructure;
using Task1Framework.Middleware;
using Task1Framework.Models;
using Task1Framework.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IStudyItemStore, InMemoryStudyItemStore>();

var app = builder.Build();

app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<TimingMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.MapGet("/", () => Results.Redirect("/api/items"));

var items = app.MapGroup("/api/items");

items.MapGet("/", (IStudyItemStore store, string? sortBy, string? order, decimal? minHours) =>
    Results.Ok(store.GetAll(sortBy, order, minHours)));

items.MapGet("/{id:guid}", (Guid id, IStudyItemStore store, HttpContext http) =>
{
    var entity = store.GetById(id);
    if (entity is null)
        return Results.Json(
            new ApiErrorEnvelope
            {
                Error = new ApiErrorBody
                {
                    Code = "NOT_FOUND",
                    Message = "Элемент с указанным идентификатором не найден.",
                    RequestId = ApiErrors.GetRequestId(http)
                }
            },
            statusCode: (int)HttpStatusCode.NotFound);
    return Results.Ok(entity);
});

items.MapPost("/", async (CreateItemRequest body, IStudyItemStore store, HttpContext http) =>
{
    var errors = StudyItemValidator.ValidateCreate(body.Title, body.EstimatedHours);
    if (errors.Count > 0)
    {
        await ApiErrors.WriteJsonAsync(http, HttpStatusCode.BadRequest, "VALIDATION_ERROR",
            string.Join(" ", errors));
        return;
    }

    var created = store.Add(body.Title!, body.EstimatedHours!.Value);
    http.Response.StatusCode = (int)HttpStatusCode.Created;
    http.Response.Headers.Location = $"/api/items/{created.Id}";
    await http.Response.WriteAsJsonAsync(created);
});

app.Run();

public partial class Program;
