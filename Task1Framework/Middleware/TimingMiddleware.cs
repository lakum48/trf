using System.Diagnostics;
using Task1Framework.Infrastructure;

namespace Task1Framework.Middleware;

public sealed class TimingMiddleware(RequestDelegate next, ILogger<TimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await next(context);
        }
        finally
        {
            sw.Stop();
            var rid = ApiErrors.GetRequestId(context);
            logger.LogInformation("Время обработки запроса: requestId={RequestId}, elapsedMs={ElapsedMs}",
                rid, sw.ElapsedMilliseconds);
        }
    }
}
