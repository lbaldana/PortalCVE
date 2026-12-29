using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class CountrySAPSearchRequestDto
    {
        public int? CountryID { get; set; }

        public string? CountryName { get; set; } = string.Empty;

        public string? CountryPrefix { get; set; } = string.Empty;
    }
}
