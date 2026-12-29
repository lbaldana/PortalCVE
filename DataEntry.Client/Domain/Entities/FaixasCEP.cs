using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Faixas de CEP
    /// </summary>
    [Table("faixas_cep_carga", Schema = "Client")]
    public class FaixasCEP
    {
        public int IdFaixa { get; set; }

        public string UF { get; set; }
        public string Localidade { get; set; } 
        public string CEP_Inicial { get; set; }
        public string CEP_Final { get;  set; }
    }
}
