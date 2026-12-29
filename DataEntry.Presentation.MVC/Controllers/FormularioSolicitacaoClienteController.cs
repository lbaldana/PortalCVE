using DataEntry.Presentation.MVC.Enums;
using DataEntry.Presentation.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers;

// Consulta do cliente pelo documento para o formulário de solicitação (Dados Gerais). Nunca bloqueia a tela:
// falha ou demora da API do cadastro de clientes devolve encontrado = null com a mensagem.
public class FormularioSolicitacaoClienteController(IDownstreamApi api, LoggedUserHelper usuario, ILogger<FormularioSolicitacaoClienteController> logger) : Controller
{
    private const string Servico = "MyApi";
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(10);
    private static readonly JsonSerializerOptions Opcoes = new() { PropertyNameCaseInsensitive = true };

    [HttpGet]
    public async Task<IActionResult> Consultar(string? tipoDocumento, string? documento, CancellationToken ct = default)
    {
        var tipo = TipoDocumento(tipoDocumento);
        tipoAtual = tipo;
        var numero = tipo == (int)DocumentTypeEnum.NIF ? documento?.Trim() : Digitos(documento);
        if (tipo is null || string.IsNullOrWhiteSpace(numero))
            return Resposta(null, [], "Informe o tipo e o número do documento para consultar o cliente.");

        using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limite.CancelAfter(Limite);
        try
        {
            using var resposta = await api.CallApiForUserAsync(Servico, o =>
            {
                o.HttpMethod = HttpMethod.Get.Method;
                o.RelativePath = $"api/client/validate-document?taxID={Uri.EscapeDataString(numero)}&documentTypeId={tipo}";
            }, User, null, limite.Token);

            if (!resposta.IsSuccessStatusCode)
            {
                logger.LogWarning("Consulta de cliente do formulário: API respondeu {Status}", (int)resposta.StatusCode);
                return Indisponivel();
            }

            var dados = JsonSerializer.Deserialize<Validacao>(await resposta.Content.ReadAsStringAsync(limite.Token), Opcoes);
            var clientes = (dados?.FoundClients ?? [])
                .Where(c => c.StatusID is null || c.StatusID < (int)ClientStatusEnum.Descartado)
                .Select(c => new ClienteEncontrado(
                    string.IsNullOrWhiteSpace(c.EntityName) ? c.CompanyName : c.EntityName,
                    c.TaxID, GupDoCadastro(c), c.StatusID, c.ClientID))
                .ToList();

            return clientes.Count > 0
                ? Resposta(true, clientes, clientes.Count == 1 ? "Cliente localizado." : $"{clientes.Count} clientes localizados com este documento.")
                : Resposta(false, [], "Cliente não localizado no cadastro. Preencha o nome do cliente.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Consulta de cliente do formulário indisponível");
            return Indisponivel();
        }
    }

    // Tipo pelo começo do texto da opção da lista ("CNPJ (Matriz)", "CPF (Pes.Fis.)", "NIF (IWRF)")
    private static int? TipoDocumento(string? texto)
    {
        var t = texto?.Trim() ?? string.Empty;
        if (t.StartsWith("CNPJ", StringComparison.OrdinalIgnoreCase)) return (int)DocumentTypeEnum.CNPJ;
        if (t.StartsWith("CPF", StringComparison.OrdinalIgnoreCase)) return (int)DocumentTypeEnum.CPF;
        if (t.StartsWith("NIF", StringComparison.OrdinalIgnoreCase)) return (int)DocumentTypeEnum.NIF;
        return null;
    }

    private static string Digitos(string? valor) => new((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    // Cliente que é a própria controladora sem descrição: o GUP é o nome do próprio cliente (mesma regra da API, ClienteCadastro)
    private static string? GupDoCadastro(ClienteApi c)
    {
        return string.IsNullOrWhiteSpace(c.ControllerDescription) && c.IsGlobalController == true && !string.IsNullOrWhiteSpace(c.EntityName) ? c.EntityName.Trim() : c.ControllerDescription;
    }

    private IActionResult Indisponivel()
        => Resposta(null, [], "Consulta de clientes indisponível no momento. Preencha os dados e continue.");

    // Botão de cadastro (cliente não localizado): só para quem tem a permissão da página de cadastro de clientes no perfil
    private bool PodeCadastrar()
    {
        try
        {
            return usuario.FrontendPermissionList?.Any(p => string.Equals(p.Url?.Trim(), "/Client/Create", StringComparison.OrdinalIgnoreCase)) == true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Permissões da sessão não lidas na consulta de cliente do formulário");
            return false;
        }
    }

    private JsonResult Resposta(bool? encontrado, IReadOnlyList<ClienteEncontrado> clientes, string mensagem)
        => Json(new { encontrado, clientes, mensagem, podeCadastrar = encontrado == false && PodeCadastrar(), tipoDocumentoId = tipoAtual });

    private int? tipoAtual;

    // Gup: o que a tela do cliente mostra como GUP é a Descrição do Controlador (Views/Client/Create.cshtml, "Cliente possui controlador/GUP")
    private sealed record ClienteEncontrado(string? Nome, string? Documento, string? Gup, int? Status, int? Id);

    private sealed class Validacao
    {
        public List<ClienteApi>? FoundClients { get; set; }
    }

    private sealed class ClienteApi
    {
        public string? EntityName { get; set; }
        public string? CompanyName { get; set; }
        public string? TaxID { get; set; }
        public string? ControllerDescription { get; set; }
        public bool? IsGlobalController { get; set; }
        public int? StatusID { get; set; }
        public int? ClientID { get; set; }
    }
}
