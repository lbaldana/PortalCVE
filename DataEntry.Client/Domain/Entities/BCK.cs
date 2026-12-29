using DataEntry.Client.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Know Your Client - Informações de continuidade do negócio e pessoal chave
    /// Background Check com tipos e pessoal
    /// </summary>
    [Table("BCK", Schema = "Client")]
    public class BCK
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do BCK
        /// </summary>
        [Key]
        public int BCKId { get; set; }
        
        #endregion

        #region Informações do Negócio
        
        /// <summary>
        /// Descrição do negócio/atividade principal
        /// </summary>
        [StringLength(1000)]
        public string? Business { get; set; }

        public DateTime? LastUpdate { get; set; }

        public string? BCKID_SN { get; set; }

        public DateTime? BCKCreation_SN { get; set; }

        public DateTime? BCKFinalization_SN { get; set; }

        #endregion

        #region Chaves Estrangeiras

        /// <summary>
        /// Identificador do tipo de BCK
        /// </summary>
        public int? BCKTypeId { get; set; }

        /// <summary>
        /// Identificador do client
        /// </summary>
        public int ClientId { get; set; }

        #endregion

        #region Auditoria

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        [Required]
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
        
        #endregion

        #region Propriedades de Navegação
        
        /// <summary>
        /// Tipo de BCK relacionado
        /// </summary>
        public virtual BCKTypes? BCKType { get; set; }

        /// <summary>
        /// Pessoal chave do BCK (executivos e responsáveis do cliente)
        /// </summary>
        public virtual ICollection<BCKPerson> BCKPeople { get; set; } = new List<BCKPerson>();

        ///// <summary>
        ///// Cliente relacionado
        ///// </summary>
        //public virtual ClientInfo? Client { get; set; }

        #endregion


        #region Comportamento (ESSÊNCIA DO DOMÍNIO)

        public bool IsFinalized => BCKFinalization_SN.HasValue;

        /// <summary>
        /// Finaliza o BCK de forma segura e consistente
        /// </summary>
        public void Finalize(DateTime finalizationDate, DateTime lastUpdate)
        {
            if (IsFinalized)
                throw new DomainException("BCK já finalizado.");

            if (finalizationDate < BCKCreation_SN)
                throw new DomainException("Data de finalização inválida.");

            BCKFinalization_SN = finalizationDate;
            LastUpdate = lastUpdate;
            ModifiedDate = DateTime.UtcNow;
        }

        #endregion


    }
    
}