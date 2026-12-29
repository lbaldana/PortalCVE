using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers;

// Comentários da solicitação: repassa à API do formulário com o token do usuário. Só GET e POST (WebDAV do IIS).
public class FormularioSolicitacaoComentariosController(IDownstreamApi api, ILogger<FormularioSolicitacaoComentariosController> logger) : Controller
{
    private const string Servico = "MyApi";
    private const string Base = "api/v1/hub/opportunity/comentarios";

    [HttpGet]
    public Task<IActionResult> Listar(long id, CancellationToken ct = default) => EncaminharAsync(HttpMethod.Get, $"{Base}/list?id={id}", null, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Incluir(long id, [FromBody] JsonElement corpo, CancellationToken ct = default)
        => EncaminharAsync(HttpMethod.Post, $"{Base}/add?id={id}", new StringContent(corpo.GetRawText(), Encoding.UTF8, new MediaTypeHeaderValue("application/json")), ct);

    private async Task<IActionResult> EncaminharAsync(HttpMethod metodo, string caminho, HttpContent? conteudo, CancellationToken ct)
    {
        try
        {
            using var resposta = await api.CallApiForUserAsync(Servico, o => { o.HttpMethod = metodo.Method; o.RelativePath = caminho; }, User, conteudo, ct);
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
            logger.LogError(ex, "Falha ao chamar a API de comentários do formulário: {Metodo} {Caminho}", metodo, caminho);
            return StatusCode(502, new { message = "Não foi possível falar com a API. Tente novamente." });
        }
    }
}
