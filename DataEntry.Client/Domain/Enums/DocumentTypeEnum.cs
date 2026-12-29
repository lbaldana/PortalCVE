using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Enums
{
    public enum DocumentTypeEnum
    {
        /// <summary>
        /// CPF do Cliente
        /// </summary>
        CPF = 1,

        /// <summary>
        /// CNPJ do Cliente
        /// </summary>
        CNPJ = 2,

        /// <summary>
        /// NIF do Cliente
        /// </summary>
        NIF = 3

    }
}
