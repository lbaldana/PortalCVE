namespace DataEntry.HUB.Application;

public record PagedResult<T>(IReadOnlyList<T> Itens, int Total, int Pagina, int TamanhoPagina)
{
    public int TotalPaginas => TamanhoPagina <= 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanhoPagina);

    public static PagedResult<T> From<TOrigem>((IReadOnlyList<TOrigem> Itens, int Total) pagina, int numeroPagina, int tamanhoPagina, Func<TOrigem, T> converter)
        => new(pagina.Itens.Select(converter).ToList(), pagina.Total, numeroPagina, tamanhoPagina);
}

public static class Paginacao
{
    public const int TamanhoMaximo = 200;

    public static (int Pagina, int Tamanho) Normalizar(int pagina, int tamanho)
        => (pagina < 1 ? 1 : pagina, tamanho < 1 ? 10 : Math.Min(tamanho, TamanhoMaximo));
}
