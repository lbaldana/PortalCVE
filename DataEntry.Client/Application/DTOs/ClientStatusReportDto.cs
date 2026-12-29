using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientStatusReportDto
    {

        public int StatusId { get; set; }

        public int ClientCount { get; set; }

        public string StatusName { get; set; }
    }
}
