namespace DataEntry.Presentation.MVC.ViewModels
{
    public class InicioViewModel
    {
        public IReadOnlyList<ModuloInicio> Modulos { get; set; } = Array.Empty<ModuloInicio>();
    }

    // Cartão de um módulo no Início: Titulo, Descricao e Botao são chaves do SharedResources; o perfil vê o cartão se abre a Url;
    // Icone é uma classe do bootstrap-icons (sem ela, bi-grid)
    public record ModuloInicio(string Titulo, string Descricao, string Botao, string Url, string? Icone = null);
}
