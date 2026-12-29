using DataEntry.Presentation.MVC.Enums;
using DataEntry.Presentation.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OfficeOpenXml;

namespace DataEntry.Presentation.MVC.Controllers;

// Telas do CRUD de solicitação HUB. O formulário trafega JSON com os nomes do dicionário (00-dicionario-campos.xlsx):
// a view não faz model binding campo a campo, só repassa para a API e devolve a resposta como veio.
public class FormularioSolicitacaoController(IDownstreamApi api, LoggedUserHelper usuario, ILogger<FormularioSolicitacaoController> logger) : Controller
{
    // Mesmo nome de serviço usado nos outros controllers do portal (seção do appsettings com a BaseUrl da API)
    private const string Servico = "MyApi";
    private const string Base = "api/v1/hub/opportunity";

    // ---------- Telas ----------
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Novo() => View("Formulario", new FormularioTela(null, "novo", PodeEditarStatusBck));

    [HttpGet]
    public IActionResult Editar(long id) => View("Formulario", new FormularioTela(id, "editar", PodeEditarStatusBck));

    [HttpGet]
    public IActionResult Detalhes(long id) => View("Formulario", new FormularioTela(id, "detalhes", PodeEditarStatusBck));

    // Campos do HUB (status e responsáveis do HUB): só Administrador e Central de Cadastro editam na tela (perfil escolhido no
    // login, guardado na sessão). A API aplica a mesma regra ao gravar.
    private bool PodeEditarStatusBck =>
        usuario.ProfileId is (int)UserProfileEnum.Administrador or (int)UserProfileEnum.CentralCadastro;

    // ---------- JSON (chamados pelo hub-form.js e hub-lista.js) ----------
    [HttpGet]
    public Task<IActionResult> Listar(int pageNumber = 1, int pageSize = 10, int? status = null, string? termo = null, int? etapa = null, string? tipo = null, string? statusCriacao = null, string? atendimento = null, string? analista = null, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/list/byUserAccess{Query(("pageNumber", pageNumber.ToString()), ("pageSize", pageSize.ToString()), ("status", status?.ToString()), ("termo", termo), ("etapa", etapa?.ToString()), ("tipo", tipo), ("statusCriacao", statusCriacao), ("atendimento", atendimento), ("analista", analista))}", null, ct);

    private const int LimiteExportacao = 20000;

    // Exportação para Excel: todo o resultado do filtro atual (a API aplica a regra de acesso)
    [HttpGet]
    public async Task<IActionResult> Exportar(int? status = null, string? termo = null, int? etapa = null, string? tipo = null, string? statusCriacao = null,
        string? atendimento = null, string? analista = null, CancellationToken ct = default)
    {
        var resposta = await EncaminharAsync(HttpMethod.Get, $"{Base}/list/byUserAccess/exportar{Query(("status", status?.ToString()), ("termo", termo), ("etapa", etapa?.ToString()),
            ("tipo", tipo), ("statusCriacao", statusCriacao), ("atendimento", atendimento), ("analista", analista))}", null, ct);
        if (resposta is not ContentResult { StatusCode: 200 } conteudo)
            return Content("Não foi possível exportar. Volte à lista e tente novamente; se continuar, entre de novo no portal.", "text/plain; charset=utf-8");

        using var doc = JsonDocument.Parse(conteudo.Content ?? "{}");
        var itens = doc.RootElement.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Array ? d.EnumerateArray().ToList() : [];
        string Texto(JsonElement e, string nome) => e.TryGetProperty(nome, out var v) && v.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined) ? v.ToString() : "";
        string Data(JsonElement e, string nome) => HubFusoHorario.DataHora(Texto(e, nome));

        var etapas = itens.Count > 0 && itens[0].TryGetProperty("statusEtapas", out var se) && se.ValueKind == JsonValueKind.Array
            ? se.EnumerateArray().Select(x => Texto(x, "etapa")).ToList()
            : ["Dados para Oportunidade", "KYC-BCK", "Independência & Conflitos", "Riscos", "PAF-Engagement"];
        var colunas = new List<string> { "Nº", "Número da Oportunidade", "Tipo de solicitação", "Status da solicitação", "Status da criação da oportunidade", "Responsável Hub",
            "Título", "Cliente", "Documento", "Opportunity Leader", "Valor total", "Etapa atual" };
        colunas.AddRange(etapas);
        colunas.AddRange(["Validação do HUB", "Criado por", "Criada em", "Submetida em", "Atualizado em", "Atualizado por"]);

        using var pacote = new ExcelPackage();
        var aba = pacote.Workbook.Worksheets.Add("Solicitações");
        for (var c = 0; c < colunas.Count; c++)
            aba.Cells[1, c + 1].Value = colunas[c];
        aba.Cells[1, 1, 1, colunas.Count].Style.Font.Bold = true;
        var linha = 2;
        foreach (var e in itens)
        {
            var submetida = Texto(e, "statusSolicitacao") != "1";
            var etapasDaLinha = e.TryGetProperty("statusEtapas", out var s) && s.ValueKind == JsonValueKind.Array ? s.EnumerateArray().Select(x => Texto(x, "situacao")).ToList() : [];
            var valores = new List<object?>
            {
                long.TryParse(Texto(e, "id"), out var id) ? id : null, Texto(e, "jupiterOpportunityId"), Texto(e, "tipoRequisicao"),
                // Rascunho devolvido ao Engagement Team continua identificado, como na lista
                submetida ? (Texto(e, "statusAtendimento") is { Length: > 0 } a ? a : "Submetida")
                    : Texto(e, "statusAtendimento") is "Pendente Engagement Team" ? "Rascunho (Pendente Engagement Team)" : "Rascunho",
                Texto(e, "statusCriacaoOportunidade"), Texto(e, "analistaAtendimentoNome") is { Length: > 0 } n ? n : Texto(e, "analistaAtendimentoEmail"),
                Texto(e, "tituloOportunidade"), Texto(e, "cliente"), Texto(e, "documento"), Texto(e, "opportunityLeaderNome"),
                decimal.TryParse(Texto(e, "expectedAmountBRL"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var valor) ? valor : null,
                Texto(e, "etapaAtual")
            };
            valores.AddRange(etapas.Select((_, i) => (object?)(i < etapasDaLinha.Count ? etapasDaLinha[i] : "")));
            valores.AddRange([Texto(e, "validacaoDrmsHub"), Texto(e, "criadoPorEmail"), Data(e, "createdDate"), Data(e, "dataSubmissao"), Data(e, "modifiedDate"), Texto(e, "modificadoPorEmail")]);
            for (var c = 0; c < valores.Count; c++)
                aba.Cells[linha, c + 1].Value = valores[c];
            linha++;
        }
        // Mesmo limite da API: avisa quando o resultado foi cortado
        if (itens.Count >= LimiteExportacao)
            aba.Cells[linha, 1].Value = $"Resultado limitado a {LimiteExportacao} linhas: refine o filtro para exportar o restante.";
        aba.Column(11).Style.Numberformat.Format = "#,##0.00";
        aba.DefaultColWidth = 22;
        return File(pacote.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"solicitacoes-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
    }

    [HttpGet]
    public Task<IActionResult> Analistas(CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/list/byUserAccess/analistas", null, ct);

    [HttpGet]
    public Task<IActionResult> Resumo(string? termo = null, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/list/byUserAccess/resumo{Query(("termo", termo))}", null, ct);

    [HttpGet]
    public Task<IActionResult> Obter(long id, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/get?id={id}", null, ct);

    // POST também para update e exclusão: o IIS (WebDAV) bloqueia PUT e DELETE vindos do navegador.
    // { id, jupiterOpportunityId, somenteIdIntegracao: true }: grava só o ID Oportunidade (qualquer status), sem rota nova no portal.
    [HttpPost, HttpPut, ValidateAntiForgeryToken]
    public Task<IActionResult> SalvarRascunho([FromBody] JsonElement corpo, CancellationToken ct = default)
        => SomenteIdIntegracao(corpo) ? EncaminharAsync(HttpMethod.Post, $"{Base}/idIntegracao", corpo, ct)
            : TemId(corpo)
            ? EncaminharAsync(HttpMethod.Post, $"{Base}/update", corpo, ct)
            : EncaminharAsync(HttpMethod.Post, $"{Base}/create/draft", corpo, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Submeter([FromBody] JsonElement corpo, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Post, $"{Base}/create/submit", corpo, ct);

    [HttpPost, HttpDelete, ValidateAntiForgeryToken]
    public Task<IActionResult> Excluir(long id, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Post, $"{Base}/delete?id={id}", null, ct);

    [HttpGet]
    public Task<IActionResult> Opcoes(string nomeInterno, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/choiceOptions/get/byField?nomeInterno={Uri.EscapeDataString(nomeInterno)}", null, ct);

    [HttpGet]
    public Task<IActionResult> ServiceLines3(CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/serviceLine3/list?pageNumber=1&pageSize=200", null, ct);

    [HttpGet]
    public Task<IActionResult> ServiceLines4(string serviceLineL3, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"{Base}/serviceLine4/get/byField?serviceLineL3={Uri.EscapeDataString(serviceLineL3)}", null, ct);

    [HttpGet]
    public Task<IActionResult> BuscarPessoas(string termo, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Get, $"api/User/Search/{Uri.EscapeDataString(termo ?? string.Empty)}", null, ct);

    // ---------- Infra ----------
    private async Task<IActionResult> EncaminharAsync(HttpMethod metodo, string caminho, JsonElement? corpo, CancellationToken ct)
    {
        HttpContent? conteudo = corpo is null
            ? null
            : new StringContent(corpo.Value.GetRawText(), Encoding.UTF8, new MediaTypeHeaderValue("application/json"));

        try
        {
            using var resposta = await api.CallApiForUserAsync(Servico, o =>
            {
                o.HttpMethod = metodo.Method;
                o.RelativePath = caminho;
            }, User, conteudo, ct);

            var texto = await resposta.Content.ReadAsStringAsync(ct);
            return new ContentResult
            {
                StatusCode = (int)resposta.StatusCode,
                ContentType = "application/json; charset=utf-8",
                Content = string.IsNullOrWhiteSpace(texto) ? "{}" : texto
            };
        }
        catch (Exception ex) when (ex is MicrosoftIdentityWebChallengeUserException or MsalUiRequiredException)
        {
            return StatusCode(401, new { message = "Sessão expirada. Entre novamente no portal." });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Falha ao chamar a API do HUB: {Metodo} {Caminho}", metodo, caminho);
            return StatusCode(502, new { message = "Não foi possível falar com a API. Tente novamente." });
        }
    }

    private static bool TemId(JsonElement corpo) =>
        corpo.ValueKind == JsonValueKind.Object
        && corpo.TryGetProperty("id", out var id)
        && id.ValueKind == JsonValueKind.Number
        && id.GetInt64() > 0;

    private static bool SomenteIdIntegracao(JsonElement corpo) =>
        TemId(corpo)
        && corpo.TryGetProperty("somenteIdIntegracao", out var s)
        && s.ValueKind == JsonValueKind.True;

    private static string Query(params (string Nome, string? Valor)[] itens)
    {
        var partes = itens.Where(i => !string.IsNullOrWhiteSpace(i.Valor))
                          .Select(i => $"{i.Nome}={Uri.EscapeDataString(i.Valor!)}");
        var q = string.Join("&", partes);
        return q.Length == 0 ? string.Empty : "?" + q;
    }
}

public record FormularioTela(long? Id, string Modo, bool PodeEditarStatusBck);
