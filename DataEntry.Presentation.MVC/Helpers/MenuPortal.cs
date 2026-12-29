using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DataEntry.Presentation.MVC.Enums;
using DataEntry.Presentation.MVC.ViewModels;

namespace DataEntry.Presentation.MVC.Helpers;

// Montagem da barra de menus (_Layout e _LayoutFull): o formulário de solicitações aparece como um item de topo, "Hub - Solicitação", logo
// depois de Oportunidades (validação de 24/11: fora do menu Oportunidades, como antes), e o menu de topo Relatórios fica só para o
// Administrador. Só muda a exibição: rota, permissão e Identity.Permission continuam iguais, e a URL sem permissão continua bloqueada pelo
// CustomAuthorizeFilter. O item só aparece para quem tem algum item de menu do formulário, e aparece uma vez só.
public static class MenuPortal
{
    public const string RotuloSolicitacao = "Hub - Solicitação";
    public const string UrlSolicitacao = "/FormularioSolicitacao";
    public const string UrlPortalClientes = "/Client/Manage";

    // Item de menu do formulário em qualquer forma: /FormularioSolicitacao e suas ações, endereço completo, "~/" ou com parâmetros, e o menu
    // da tela antiga (/HUB/Index, que redireciona para o formulário e ainda pode estar ligado a perfis em ambientes que tiveram essa tela)
    private static readonly Regex UrlDoFormulario = new(@"^/(FormularioSolicitacao(/.*)?|HUB(/Index)?)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool EhSolicitacao(PermissionViewModel p) => UrlDoFormulario.IsMatch(Url(p));

    // Item "Hub - Solicitação": um só, sempre para a rota do formulário, quando o perfil tem algum item de menu do formulário
    public static PermissionViewModel? ItemSolicitacao(IReadOnlyList<PermissionViewModel> itens)
    {
        var item = itens.FirstOrDefault(p => string.Equals(Url(p), UrlSolicitacao, StringComparison.OrdinalIgnoreCase)) ?? itens.FirstOrDefault(EhSolicitacao);
        return item is null ? null : new PermissionViewModel { Type = item.Type, Key = item.Key, Description = RotuloSolicitacao, Url = UrlSolicitacao };
    }

    public static bool EhRelatorios(PermissionViewModel p)
        => Texto(p.Description) == "relatorios" || NoModulo(p, "/Report");

    public static bool OcultaRelatorios(PermissionViewModel p, int perfil)
        => perfil != (int)UserProfileEnum.Administrador && EhRelatorios(p);

    // Menu de topo depois do qual entra o item: "Oportunidades" (Dashboard e Consultar), pela descrição ou, sem ela, pela URL do módulo
    // (/Opportunity, sem confundir com /OpportunityRequest); null quando o perfil não tem esse menu (o item vai para o fim da barra)
    public static PermissionViewModel? MenuAntesDaSolicitacao(IReadOnlyList<PermissionViewModel> pais)
        => pais.FirstOrDefault(p => Texto(p.Description) == "oportunidades") ?? pais.FirstOrDefault(p => NoModulo(p, "/Opportunity"));

    // Tela de início: a barra mostra só a marca, as notificações e o usuário; nas demais telas, o menu completo do perfil
    public static bool NaTelaDeInicio(string? controller) => string.Equals(controller, "Inicio", StringComparison.OrdinalIgnoreCase);

    // Tela de início: o perfil abre a URL quando tem a permissão "frontend" dela (mesma comparação do CustomAuthorizeFilter)
    public static bool PodeAbrir(IEnumerable<PermissionViewModel> permissoes, string url)
    {
        var caminho = url.Trim('/').Split('/');
        return permissoes.Any(p =>
        {
            var modelo = (p.Url ?? string.Empty).Trim('/').Split('/');
            return modelo.Length == caminho.Length && modelo.Select((s, i) =>
                (s.StartsWith('{') && s.EndsWith('}') && int.TryParse(caminho[i], out _)) || string.Equals(s, caminho[i], StringComparison.OrdinalIgnoreCase)).All(ok => ok);
        });
    }

    // Pai sem URL própria que só tinha itens do formulário (chaves n.x): sem eles, sai da barra em vez de virar um link vazio
    public static bool FicaVazio(PermissionViewModel pai, IReadOnlyList<PermissionViewModel> itensDoFormulario)
    {
        if (Url(pai).Length != 0 || !decimal.TryParse(pai.Key, NumberStyles.Any, CultureInfo.InvariantCulture, out var chavePai))
            return false;
        return itensDoFormulario.Any(s => decimal.TryParse(s.Key, NumberStyles.Any, CultureInfo.InvariantCulture, out var chave) && chave % 1 != 0 && Math.Floor(chave) == chavePai);
    }

    private static bool NoModulo(PermissionViewModel p, string modulo)
    {
        var url = Url(p);
        return string.Equals(url, modulo, StringComparison.OrdinalIgnoreCase) || url.StartsWith(modulo + "/", StringComparison.OrdinalIgnoreCase);
    }

    // Caminho da URL sem "~", servidor, parâmetros e barra final; "#" e vazio viram ""
    private static string Url(PermissionViewModel p)
    {
        var url = (p.Url ?? string.Empty).Trim().TrimStart('~');
        if (Uri.TryCreate(url, UriKind.Absolute, out var completa) && (completa.Scheme == Uri.UriSchemeHttp || completa.Scheme == Uri.UriSchemeHttps))
            url = completa.AbsolutePath;
        var corte = url.IndexOfAny(new[] { '?', '#' });
        return (corte >= 0 ? url[..corte] : url).TrimEnd('/');
    }

    // Minúsculas e sem acento, para "Relatórios", "Relatorios" ou "RELATÓRIOS"
    private static string Texto(string? valor)
    {
        var decomposto = (valor ?? string.Empty).Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        return new string(decomposto.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
    }
}
