using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Enums
{
    public enum UserProfileEnum
    {
        /// <summary>
        /// Usuário Administrador
        /// </summary>
        Administrador = 1,

        /// <summary>
        /// Usuário Executivo
        /// </summary>
        Executivo = 2,

        /// <summary>
        /// Usuário Central de Cadastro
        /// </summary>
        CentralCadastro = 3
    }
}
