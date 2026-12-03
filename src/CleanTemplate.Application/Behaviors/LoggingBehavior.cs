using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanTemplate.Application.Behaviors;

/// <summary>Logs the name and duration of each request, never its contents, which may be private.</summary>
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var start = Stopwatch.GetTimestamp();
        var outcome = "failed";
        try
        {
            var response = await next(cancellationToken);
            outcome = "succeeded";
            return response;
        }
        finally
        {
            logger.LogInformation("{Request} {Outcome} in {ElapsedMs:0} ms",
                typeof(TRequest).Name, outcome, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }
    }
}
