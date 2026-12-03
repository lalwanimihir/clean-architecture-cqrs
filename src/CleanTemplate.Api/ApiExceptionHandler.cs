using CleanTemplate.Application.Common;
using CleanTemplate.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CleanTemplate.Api;

/// <summary>The one place where exceptions become HTTP errors. Unknown errors become a 500 without details.</summary>
public class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationException ex => new HttpValidationProblemDetails(
                ex.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = 400
            },
            NotFoundException ex => new ProblemDetails { Status = 404, Detail = ex.Message },
            ConflictException ex => new ProblemDetails { Status = 409, Detail = ex.Message },
            DomainException ex => new ProblemDetails { Status = 409, Detail = ex.Message },
            BadHttpRequestException ex => new ProblemDetails { Status = ex.StatusCode, Detail = "The request could not be read." },
            _ => null
        };

        if (problem is null)
        {
            return false;
        }

        context.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem });
    }
}
