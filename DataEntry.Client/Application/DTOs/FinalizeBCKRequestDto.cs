using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    namespace DataEntry.Client.Application.DTOs
    {
        public class FinalizeBckRequestDto
        {
            // Identificação
            public int ClientId { get; set; }

            /// <summary>
            /// 0 = BCK ainda não existe (criar + finalizar)
            /// >0 = BCK existente (apenas finalizar)
            /// </summary>
            public int BckId { get; set; }

            // Dados de negócio
            public string Business { get; set; } = string.Empty;
            public int BCKTypeId { get; set; }

            public string BCKID_SN { get; set; } = string.Empty;

            public string BCKCreation_SN { get; set; }
            public string BCKFinalization_SN { get; set; }

            /// <summary>
            /// Data calculada: BckFinalization_SN + 3 anos
            /// </summary>
            public string LastUpdate { get; set; }

            public bool isMigrated { get; set; }
        }
    }
}
