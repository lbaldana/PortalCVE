using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class CountryStatesSAPDto
    {
        public int Id { get; set; }
        public string CountryPrefix { get; set; } = string.Empty;
        public string States { get; set; } = string.Empty;
        public string StatesName { get; set; } = string.Empty;
    }
}
