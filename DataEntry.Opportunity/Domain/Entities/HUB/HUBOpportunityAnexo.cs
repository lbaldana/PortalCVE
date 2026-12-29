namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Tipos de anexo (HUB.HUBOpportunityAnexoCategoria, MUD-45/MUD-32/MUD-84): só os ativos aparecem na tela
public class HUBOpportunityAnexoCategoria
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public bool Ativa { get; set; }
    public string? Aba { get; set; }
}

// Anexo de uma solicitação (metadados). Situacao: 1 envio pendente, 2 disponível, 3 remoção pendente, 4 removido (exclusão lógica).
public class HUBOpportunityAnexo
{
    public const byte Disponivel = 2, Removido = 4;
    public const string ProvedorBanco = "Banco";

    public long Id { get; set; }
    public long HUBOpportunityId { get; set; }
    public int? CategoriaId { get; set; }
    public byte Situacao { get; set; }
    public string Provedor { get; set; } = ProvedorBanco;
    public string NomeArquivoOriginal { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public long? TamanhoBytes { get; set; }
    public byte[]? HashSha256 { get; set; }
    public string? IdArquivoExterno { get; set; }
    public string CriadoPorEmail { get; set; } = string.Empty;
    public string? ModificadoPorEmail { get; set; }
    public bool ExclusaoLogica { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public void Remover(string usuarioEmail, DateTime agoraUtc)
    {
        Situacao = Removido;
        ExclusaoLogica = true;
        ModificadoPorEmail = usuarioEmail;
        ModifiedDate = agoraUtc;
    }
}

// Conteúdo do arquivo no armazenamento provisório (HUB.HUBOpportunityAnexoConteudo, MUD-93)
public class HUBOpportunityAnexoConteudo
{
    public long AnexoId { get; set; }
    public byte[] Conteudo { get; set; } = [];
    public DateTime CreatedDate { get; set; }
}

// Regras do arquivo: PDF, JPG, PNG, Word, PowerPoint e Excel até 15 MB, conferidos pela extensão e pelo começo do conteúdo
// (.docx, .pptx e .xlsx são ZIP: assinatura PK; .doc, .ppt e .xls são OLE: assinatura D0CF11E0). Texto renomeado é recusado.
public static class HUBAnexoRegras
{
    public const long TamanhoMaximo = 15L * 1024 * 1024;

    // Limite da requisição de upload (multipart): o arquivo mais 1 MB para os cabeçalhos do formulário
    public const long LimiteRequisicao = TamanhoMaximo + 1024 * 1024;

    public const string MensagemTamanho = "O arquivo passa de 15 MB.";

    public const string MensagemFormato = "Envie um arquivo PDF, JPG, PNG, Word (.doc, .docx), PowerPoint (.ppt, .pptx) ou Excel (.xls, .xlsx).";

    private static readonly Dictionary<string, (string Tipo, byte[][] Assinaturas)> Formatos = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = ("application/pdf", [[0x25, 0x50, 0x44, 0x46]]),
        [".png"] = ("image/png", [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]]),
        [".jpg"] = ("image/jpeg", [[0xFF, 0xD8, 0xFF]]),
        [".jpeg"] = ("image/jpeg", [[0xFF, 0xD8, 0xFF]]),
        [".docx"] = ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", [[0x50, 0x4B, 0x03, 0x04]]),
        [".doc"] = ("application/msword", [[0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1]]),
        [".pptx"] = ("application/vnd.openxmlformats-officedocument.presentationml.presentation", [[0x50, 0x4B, 0x03, 0x04]]),
        [".ppt"] = ("application/vnd.ms-powerpoint", [[0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1]]),
        [".xlsx"] = ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", [[0x50, 0x4B, 0x03, 0x04]]),
        [".xls"] = ("application/vnd.ms-excel", [[0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1]]),
        [".xlsm"] = ("application/vnd.ms-excel.sheet.macroEnabled.12", [[0x50, 0x4B, 0x03, 0x04]]),
    };

    // Formatos padrão (todos os tipos, menos os de ExtensoesDoTipo)
    public static IReadOnlyCollection<string> Extensoes => Formatos.Keys.Where(e => e != ".xlsm").ToList();

    // PAF draft: só Excel com macros (.xlsm), como o arquivo do processo offline (23/11). Anexo já enviado em outro formato continua
    public const string TipoPafDraft = "RSC_PAF_DRAFT";
    public const string MensagemFormatoPafDraft = "Envie a PAF draft em Excel com macros (.xlsm).";
    // Calculadora de risco: os formatos padrão e também Excel com macros (.xlsm) (24/11)
    public const string TipoCalculadoraRisco = "RSC_CALCULADORA_RISCO";
    public const string MensagemFormatoCalculadora = "Envie um arquivo PDF, JPG, PNG, Word (.doc, .docx), PowerPoint (.ppt, .pptx) ou Excel (.xls, .xlsx, .xlsm).";
    private static readonly Dictionary<string, string[]> ExtensoesDoTipo = new(StringComparer.OrdinalIgnoreCase)
    {
        [TipoPafDraft] = [".xlsm"],
        [TipoCalculadoraRisco] = [.. Formatos.Keys],
    };

    public static IReadOnlyCollection<string> ExtensoesDe(string? codigoTipo)
        => codigoTipo is not null && ExtensoesDoTipo.TryGetValue(codigoTipo.Trim(), out var e) ? e : Extensoes;

    public static string MensagemFormatoDe(string? codigoTipo) => codigoTipo?.Trim().ToUpperInvariant() switch
    {
        TipoPafDraft => MensagemFormatoPafDraft,
        TipoCalculadoraRisco => MensagemFormatoCalculadora,
        _ => MensagemFormato,
    };

    // Nome sem caminho, sem caracteres de controle e sem os reservados do Windows (o nome vai no cabeçalho do download)
    public static string NomeSeguro(string? nomeArquivo)
    {
        var nome = Path.GetFileName((nomeArquivo ?? string.Empty).Replace('\\', '/'));
        var limpo = new string(nome.Where(c => !char.IsControl(c) && "\"/\\:*?<>|".IndexOf(c) < 0).ToArray());
        return limpo.Trim().TrimEnd('.');
    }

    // Tipo do conteúdo quando a extensão vale para o tipo de anexo e a assinatura bate; null quando o arquivo não é aceito
    public static string? TipoAceito(string nomeArquivo, ReadOnlySpan<byte> conteudo, string? codigoTipo = null)
    {
        var ext = Path.GetExtension(nomeArquivo ?? string.Empty);
        if (!ExtensoesDe(codigoTipo).Contains(ext, StringComparer.OrdinalIgnoreCase) || !Formatos.TryGetValue(ext, out var f))
            return null;
        foreach (var a in f.Assinaturas)
            if (conteudo.Length >= a.Length && conteudo[..a.Length].SequenceEqual(a))
                return f.Tipo;
        return null;
    }
}
