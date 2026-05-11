using Task1Framework.Infrastructure;

namespace Task1Framework.Middleware;

public sealed class RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var rid = ApiErrors.GetRequestId(context);
        logger.LogInformation("Запрос: requestId={RequestId}, {Method} {Path}",
            rid, context.Request.Method, context.Request.Path + context.Request.QueryString);

        await next(context);

        logger.LogInformation("Ответ: requestId={RequestId}, statusCode={StatusCode}",
            rid, context.Response.StatusCode);
    }
}
