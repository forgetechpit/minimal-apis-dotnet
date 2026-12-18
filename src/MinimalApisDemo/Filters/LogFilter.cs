namespace MinimalApisDemo.Filters;

// Log de entrada aplicado ao grupo inteiro, sem tocar em nenhum handler.
public sealed class LogFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var logger = http.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("Endpoints");

        logger.LogInformation("{Metodo} {Rota}", http.Request.Method, http.Request.Path);

        return await next(context);
    }
}
