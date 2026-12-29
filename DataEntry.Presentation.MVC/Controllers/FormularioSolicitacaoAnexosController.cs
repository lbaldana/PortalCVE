using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;

namespace DataEntry.Presentation.MVC.Controllers;

// Anexos da aba KYC-BCK (BCK e QSA): repassa à API do formulário com o token do usuário. Só GET e POST (WebDAV do IIS).
// URLs cadastradas pela MUD-45: /FormularioSolicitacaoAnexos/Configuracao, Listar/{id}, Enviar/{id}, Baixar/{id} e Remover/{id}.
public class FormularioSolicitacaoAnexosController(IDownstreamApi api, ILogger<FormularioSolicitacaoAnexosController> logger) : Controller
{
    private const string Servico = "MyApi";
    private const string Base = "api/v1/hub/opportunity/anexos";
    // Mesmo limite da API (HUBAnexoRegras): 15 MB por arquivo; a requisição aceita o arquivo mais 1 MB de cabeçalhos do formulário
    private const long TamanhoMaximo = 15L * 1024 * 1024;
    private const long LimiteRequisicao = TamanhoMaximo + 1024 * 1024;
    private const string MensagemTamanho = "O arquivo passa de 15 MB.";

    [HttpGet]
    public Task<IActionResult> Configuracao(CancellationToken ct = default) => EncaminharAsync(HttpMethod.Get, $"{Base}/configuracao", null, ct);

    [HttpGet]
    public Task<IActionResult> Listar(long id, CancellationToken ct = default) => EncaminharAsync(HttpMethod.Get, $"{Base}/list?id={id}", null, ct);

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(LimiteRequisicao)]
    [RequestFormLimits(MultipartBodyLengthLimit = LimiteRequisicao)]
    public async Task<IActionResult> Enviar(long id, int categoriaId, IFormFile? arquivo, CancellationToken ct = default)
    {
        if (arquivo is null || arquivo.Length == 0)
            return BadRequest(new { message = "Escolha um arquivo.", errors = new[] { new { id = "arquivo", message = "Escolha um arquivo." } } });
        if (arquivo.Length > TamanhoMaximo)
            return BadRequest(new { message = MensagemTamanho, errors = new[] { new { id = "arquivo", message = MensagemTamanho } } });

        using var conteudo = new MultipartFormDataContent();
        var stream = new StreamContent(arquivo.OpenReadStream());
        stream.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(arquivo.ContentType) ? "application/octet-stream" : arquivo.ContentType);
        conteudo.Add(stream, "arquivo", Path.GetFileName(arquivo.FileName));
        return await EncaminharAsync(HttpMethod.Post, $"{Base}/upload?id={id}&categoriaId={categoriaId}", conteudo, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Baixar(long id, CancellationToken ct = default)
    {
        try
        {
            using var resposta = await api.CallApiForUserAsync(Servico, o => { o.HttpMethod = HttpMethod.Get.Method; o.RelativePath = $"{Base}/download?anexoId={id}"; }, User, null, ct);
            if (!resposta.IsSuccessStatusCode)
                return await Repassar(resposta, ct);
            var bytes = await resposta.Content.ReadAsByteArrayAsync(ct);
            var tipo = resposta.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var nome = resposta.Content.Headers.ContentDisposition?.FileNameStar ?? resposta.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? $"anexo-{id}";
            return File(bytes, tipo, nome);
        }
        catch (Exception ex) when (ex is MicrosoftIdentityWebChallengeUserException or MsalUiRequiredException)
        {
            return StatusCode(401, new { message = "Sessão expirada. Entre novamente no portal." });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Falha ao baixar o anexo {Id} na API do formulário", id);
            return StatusCode(502, new { message = "Não foi possível falar com a API. Tente novamente." });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Remover(long id, CancellationToken ct = default) => EncaminharAsync(HttpMethod.Post, $"{Base}/remove?anexoId={id}", null, ct);

    private async Task<IActionResult> EncaminharAsync(HttpMethod metodo, string caminho, HttpContent? conteudo, CancellationToken ct)
    {
        try
        {
            using var resposta = await api.CallApiForUserAsync(Servico, o => { o.HttpMethod = metodo.Method; o.RelativePath = caminho; }, User, conteudo, ct);
            return await Repassar(resposta, ct);
        }
        catch (Exception ex) when (ex is MicrosoftIdentityWebChallengeUserException or MsalUiRequiredException)
        {
            return StatusCode(401, new { message = "Sessão expirada. Entre novamente no portal." });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Falha ao chamar a API de anexos do formulário: {Metodo} {Caminho}", metodo, caminho);
            return StatusCode(502, new { message = "Não foi possível falar com a API. Tente novamente." });
        }
    }

    private static async Task<IActionResult> Repassar(HttpResponseMessage resposta, CancellationToken ct)
    {
        var texto = await resposta.Content.ReadAsStringAsync(ct);
        return new ContentResult
        {
            StatusCode = (int)resposta.StatusCode,
            ContentType = "application/json; charset=utf-8",
            Content = string.IsNullOrWhiteSpace(texto) ? "{}" : texto
        };
    }
}
