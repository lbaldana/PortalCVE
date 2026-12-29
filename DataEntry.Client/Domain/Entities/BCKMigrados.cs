using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Know Your Client - Informações de continuidade do negócio e pessoal chave
    /// Background Check com tipos e pessoal
    /// </summary>
    [Table("BCKMigrados", Schema = "Client")]
    public class BCKMigrados
    {
        #region Chave Primária

        /// <summary>
        /// Identificador único
        /// </summary>
        [Key]
        public int Id { get; set; }

        #endregion

        #region Informações do Negócio

        [StringLength(200)]
        public string DocumentNumber { get; set; }

        [StringLength(50)]
        public string PersonName { get; set; }

        [StringLength(200)]
        public string DocumentNumberFomatted { get; set; }

        [StringLength(50)]
        public string GroupName { get; set; }

        public DateTime? BCKFinalization_SN { get; set; }

        public DateTime? LastUpdate { get; set; }

        #endregion


    }
}
