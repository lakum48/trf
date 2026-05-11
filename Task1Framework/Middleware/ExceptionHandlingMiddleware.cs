using Task1Framework.Infrastructure;

namespace Task1Framework.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Необработанное исключение, requestId={RequestId}", ApiErrors.GetRequestId(context));
            if (context.Response.HasStarted)
                throw;
            await ApiErrors.WriteJsonAsync(context, System.Net.HttpStatusCode.InternalServerError,
                "INTERNAL_ERROR", "Внутренняя ошибка сервиса.");
        }
    }
}
