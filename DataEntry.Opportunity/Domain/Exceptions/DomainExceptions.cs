namespace DataEntry.Opportunity.Domain.Exceptions;

public sealed record CampoErro(string Campo, string Mensagem);

public class NotFoundException(string message) : Exception(message);

public class BusinessRuleException(string message) : Exception(message);

public class AcessoNegadoException(string message) : Exception(message);

public class DomainValidationException(string message, IReadOnlyCollection<CampoErro> erros) : Exception(message)
{
    public IReadOnlyCollection<CampoErro> Erros { get; } = erros;
}

public class RequestValidationException(IReadOnlyCollection<CampoErro> erros)
    : Exception("A requisição possui campos inválidos.")
{
    public IReadOnlyCollection<CampoErro> Erros { get; } = erros;
}
