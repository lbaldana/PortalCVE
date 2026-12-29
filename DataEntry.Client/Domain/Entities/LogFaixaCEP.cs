using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Entidade central para dados pessoais - Modelo agnóstico
    /// Pessoas externas que podem ter múltiplos cargos e contatos centralizados
    /// </summary>
    [Table("LogFaixaCEP", Schema = "Client")]
    public class LogFaixaCEP
    {
        public int Id { get; set; }
        public DateTime? DataHora { get; set; }
        public string? Origem { get; set; }
        public string? CEPInformado { get; set; }
        public string? CEPAjustado { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
