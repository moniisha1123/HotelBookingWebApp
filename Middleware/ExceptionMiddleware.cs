using HotelBooking.Logging;
using Microsoft.AspNetCore.Diagnostics;

public class ExceptionMiddleware : IExceptionHandler
{
    private readonly IServiceProvider _serviceProvider;

    public ExceptionMiddleware(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<LoggerService>();
        logger.LogError(exception.Message, exception);

        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("Something went wrong");

        return true;
    }
}