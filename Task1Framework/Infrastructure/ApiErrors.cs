using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Task1Framework.Models;

namespace Task1Framework.Infrastructure;

public static class ApiErrors
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static string GetRequestId(HttpContext httpContext) =>
        httpContext.Items[HttpContextItemKeys.RequestId] as string
        ?? httpContext.TraceIdentifier;

    public static Task WriteJsonAsync(HttpContext httpContext, HttpStatusCode status, string code, string message)
    {
        httpContext.Response.StatusCode = (int)status;
        httpContext.Response.ContentType = "application/json; charset=utf-8";
        var rid = GetRequestId(httpContext);
        var body = new ApiErrorEnvelope
        {
            Error = new ApiErrorBody { Code = code, Message = message, RequestId = rid }
        };
        return httpContext.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}
