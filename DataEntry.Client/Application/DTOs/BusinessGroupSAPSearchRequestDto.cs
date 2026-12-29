using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class BusinessGroupSAPSearchRequestDto
    {
        public int? GroupCode { get; set; }
        public string? GroupName { get; set; }
    }
}
