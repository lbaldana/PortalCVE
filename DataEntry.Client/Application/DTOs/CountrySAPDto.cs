using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class CountrySAPDto
    {
        public int CountryID { get; set; }
        public string CountryPrefix { get; set; } = string.Empty;
        public int? ZipCodeLength { get; set; }
        public int? ZipCodeRule { get; set; }
        public bool ZipCodeRequired { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
    }
}
