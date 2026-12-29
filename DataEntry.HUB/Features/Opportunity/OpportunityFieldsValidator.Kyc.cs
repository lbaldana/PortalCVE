using FluentValidation;

namespace DataEntry.HUB.Features.Opportunity;

public partial class OpportunityFieldsValidator
{
    private const int TamanhoItemKyc = 255;
    private const int MaximoItensKyc = 50;

    partial void RegrasExtras()
    {
        RuleFor(x => x.ClientesAdicionais).Must(l => l is null || l.Count <= MaximoItensKyc)
            .WithMessage($"Informe no máximo {MaximoItensKyc} clientes adicionais.");
        RuleFor(x => x.PesquisasAdicionais).Must(l => l is null || l.Count <= MaximoItensKyc)
            .WithMessage($"Informe no máximo {MaximoItensKyc} pesquisas adicionais.");
        RuleForEach(x => x.ClientesAdicionais).ChildRules(item =>
        {
            item.RuleFor(c => c.RazaoSocial).MaximumLength(TamanhoItemKyc);
            item.RuleFor(c => c.Documento).MaximumLength(TamanhoItemKyc);
        });
        RuleForEach(x => x.PesquisasAdicionais).ChildRules(item =>
        {
            item.RuleFor(p => p.NomeCompleto).MaximumLength(TamanhoItemKyc);
            item.RuleFor(p => p.Funcao).MaximumLength(TamanhoItemKyc);
            // CPF com dígito errado: o rascunho salva e o submit recusa, como o documento dos Dados Gerais (25/11)
            item.RuleFor(p => p.Cpf).MaximumLength(TamanhoItemKyc);
        });
        RuleFor(x => x.PesquisasQsa).Must(l => l is null || l.Count <= MaximoItensKyc)
            .WithMessage($"Informe no máximo {MaximoItensKyc} pessoas na Pesquisa QSA.");
        RuleForEach(x => x.PesquisasQsa).ChildRules(item =>
        {
            item.RuleFor(p => p.NomeCompleto).NotEmpty().WithMessage("Informe o Nome completo.").MaximumLength(TamanhoItemKyc);
            item.RuleFor(p => p.Funcao).NotEmpty().WithMessage("Informe a Função.").MaximumLength(TamanhoItemKyc);
            // A coluna guarda 11 dígitos: sem dígito ou com mais de 11 é recusado no salvar; dígito errado, no submit
            item.RuleFor(p => p.Cpf).Must(c => CpfMascarado(c) || Digitos(c).Length > 0).WithMessage("Informe o CPF.")
                .Must(c => CpfMascarado(c) || Digitos(c).Length <= 11).WithMessage(MensagemCpfInvalido);
        });

        RegrasDeNegocio();
    }

    internal static readonly string MensagemCpfInvalido = $"Número do documento inválido para {DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.Cpf}.";

    private static bool CpfMascarado(string? cpf) => DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.CpfMascarado(cpf);
    private static string Digitos(string? cpf) => DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.Digitos(cpf);

    // Vazio, mascarado (volta como a API devolveu; a gravação mantém o salvo) ou com os dígitos verificadores corretos
    internal static bool CpfAceito(string? cpf)
        => string.IsNullOrWhiteSpace(cpf) || DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.CpfMascarado(cpf)
           || DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.Valido(DataEntry.Opportunity.Domain.Entities.HUB.HUBDocumento.Cpf, cpf);
}
