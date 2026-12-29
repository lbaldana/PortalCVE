using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class BckPersonTypeOptionDto
    {
        /// <summary>
        /// ID do tipo de pessoa
        /// </summary>
        public int BCKPersonnelTypeId { get; set; }

        /// <summary>
        /// Nome do tipo de pessoa
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Código do tipo de pessoa
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// Descrição do tipo de pessoa
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Indica se o tipo de pessoa está ativo
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Data de criação do tipo de pessoa
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data de modificação do tipo de pessoa
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}
