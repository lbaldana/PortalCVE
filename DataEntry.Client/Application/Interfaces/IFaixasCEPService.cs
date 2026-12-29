using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Application.Interfaces
{
    public interface IFaixasCEPService
    {
        /// <summary>
        /// Retorna a faixa de CEP de acordo com a localidade (cidade) e UF (estado)
        /// </summary>
        /// <param name="localidade"></param>
        /// <param name="uf"></param>
        /// <returns></returns>
        Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf);
    }
}
