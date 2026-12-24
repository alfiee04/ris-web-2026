using Microsoft.AspNetCore.Mvc;
namespace Antrakt.Services;
public sealed class ApiErrorMiddleware(RequestDelegate next, ILogger<ApiErrorMiddleware> log)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch(ApiException e)
        {
            if(context.Response.HasStarted) throw;
            context.Response.Clear();
            context.Response.StatusCode=e.StatusCode;
            await context.Response.WriteAsJsonAsync(new ProblemDetails{Status=e.StatusCode,Title=e.Message});
        }
        catch(Exception e)
        {
            if(context.Response.HasStarted) throw;
            log.LogError("API error: {Method} {Path}; type={ErrorType}",context.Request.Method,context.Request.Path,e.GetType().Name);
            context.Response.Clear();
            context.Response.StatusCode=500;
            await context.Response.WriteAsJsonAsync(new ProblemDetails{Status=500,Title="Внутренняя ошибка сервера."});
        }
    }
}
