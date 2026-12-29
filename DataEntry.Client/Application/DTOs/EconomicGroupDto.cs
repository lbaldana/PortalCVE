using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class EconomicGroupDto
    {
        public int Id { get; set; }
        public int YcsGrupoEmprCod { get; set; }
        public string GenDesc { get; set; } = string.Empty;
    }
}
