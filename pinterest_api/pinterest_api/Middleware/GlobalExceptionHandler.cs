using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookShopProj.Middleware
{
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Mvc;

    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            
            if (httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation(
                    "HTTP request cancelled. TraceId: {TraceId}. Exception: {Type}",
                    httpContext.TraceIdentifier,
                    exception.GetType().Name);

                return true;
            }

            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);

            if (httpContext.Response.HasStarted)
                return false;

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "InternalServerError",
                Detail = "Виникла внутрішня помилка сервера.",
                Instance = httpContext.Request.Path
            };

            problem.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            httpContext.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            try
            {
                await httpContext.Response.WriteAsJsonAsync(
                    problem,
                    cancellationToken: httpContext.RequestAborted);

                return true;
            }
            catch (OperationCanceledException)
                when (httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation(
                    "Response cancelled. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);

                return true;
            }
        }
    }
}
