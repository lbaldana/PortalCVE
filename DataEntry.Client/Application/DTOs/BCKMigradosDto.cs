using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class BCKMigradosDto
    {
        public int Id { get; set; }

        public string DocumentNumber { get; set; }

        public string PersonName { get; set; }

        public string DocumentNumberFormatted { get; set; }

        public string GroupName { get; set; }

        public DateTime? BCKFinalization_SN { get; set; }

        public DateTime? LastUpdate { get; set; }
    }
}
