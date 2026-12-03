using FluentValidation;
using MediatR;

namespace CleanTemplate.Application.Behaviors;

/// <summary>Runs every validator of a request before its handler. A bad request never reaches the handler.</summary>
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var errors = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validator in validators)
        {
            errors.AddRange((await validator.ValidateAsync(request, cancellationToken)).Errors);
        }

        return errors.Count > 0 ? throw new ValidationException(errors) : await next(cancellationToken);
    }
}
