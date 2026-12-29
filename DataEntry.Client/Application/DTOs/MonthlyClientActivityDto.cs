using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class MonthlyClientActivityDto
    {

        public DateTime YearMonth { get; set; } = default!;           // ex: "2025-01"

        public string YearMonthLabel { get; set; } = default!;           // ex: "2025-01"
        public int NewCount { get; set; }                           // cadastros novos
        public int EditSmartnetCount { get; set; }                  // IsOriginal = 1
        public int EditCVECount { get; set; }                       // IsOriginal = 0
        public int EditTotal { get; set; }


        
    }
}
