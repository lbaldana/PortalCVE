using DataEntry.Opportunity.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace DataEntry.Presentation.Common;

public sealed class DomainExceptionFilter(ILogger<DomainExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        (int Status, string Mensagem, IReadOnlyCollection<CampoErro> Erros)? resultado = context.Exception switch
        {
            RequestValidationException e => (StatusCodes.Status400BadRequest, e.Message, e.Erros),
            UnauthorizedAccessException e => (StatusCodes.Status401Unauthorized, e.Message, Array.Empty<CampoErro>()),
            AcessoNegadoException e => (StatusCodes.Status403Forbidden, e.Message, Array.Empty<CampoErro>()),
            NotFoundException e => (StatusCodes.Status404NotFound, e.Message, Array.Empty<CampoErro>()),
            BusinessRuleException e => (StatusCodes.Status409Conflict, e.Message, Array.Empty<CampoErro>()),
            DomainValidationException e => (StatusCodes.Status422UnprocessableEntity, e.Message, e.Erros),
            _ => null
        };

        if (resultado is null)
            return;

        var (status, mensagem, erros) = resultado.Value;
        logger.LogWarning("{Status} em {Path}: {Mensagem}", status, context.HttpContext.Request.Path, mensagem);

        context.Result = new ObjectResult(new ApiResponse
        {
            Success = false,
            Message = mensagem,
            Errors = erros.Select(e => new ValidationError(NomeJson(e.Campo), e.Mensagem)).ToList()
        })
        { StatusCode = status };
        context.ExceptionHandled = true;
    }

    // "Splits[0].SplitLeaderEmail" -> "splits[0].splitLeaderEmail"
    private static string NomeJson(string campo)
        => string.Join('.', campo.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
