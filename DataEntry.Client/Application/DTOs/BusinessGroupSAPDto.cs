using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class BusinessGroupSAPDto
    {
        public int Id { get; set; }
        public int YcsGrupoEmprCod { get; set; }
        public string Grupo { get; set; } = string.Empty;
    }
}
