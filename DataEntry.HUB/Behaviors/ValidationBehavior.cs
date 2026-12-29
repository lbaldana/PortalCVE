using DataEntry.Opportunity.Domain.Exceptions;
using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var contexto = new ValidationContext<TRequest>(request);
            var resultados = await Task.WhenAll(validators.Select(v => v.ValidateAsync(contexto, cancellationToken)));

            var erros = resultados
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .Select(f => new CampoErro(f.PropertyName, f.ErrorMessage))
                .ToList();

            if (erros.Count > 0)
                throw new RequestValidationException(erros);
        }

        return await next(cancellationToken);
    }
}
